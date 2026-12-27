using Microsoft.Extensions.Options;

using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Roles;
using NovaCore.Accounts.Application.Abstractions.Persistence.Users;
using NovaCore.Accounts.Application.Abstractions.Security;
using NovaCore.Accounts.Application.Abstractions.Verification;
using NovaCore.Accounts.Domain.Auth.Accounts;
using NovaCore.Accounts.Domain.Auth.Constants;
using NovaCore.Accounts.Domain.Auth.Enums;
using NovaCore.Accounts.Domain.Users;
using NovaCore.Accounts.Domain.Users.Enums;
using NovaCore.BuildingBlock.Application.Abstractions.Security;
using NovaCore.BuildingBlock.Domain.ValueObjects;

namespace NovaCore.Accounts.Application.Features.Auth.Invitations.Commands.CreateAppAdmin;

public sealed class CreateAppAdminHandler(
    IAccountReadService accountReadService,
    IAccountWriteService accountWriteService,
    IUserWriteService userWriteService,
    IRoleReadService roleReadService,
    IPasswordService passwordService,
    IEmailVerificationService emailVerificationService,
    IInvitationSender invitationSender,
    AppInvitations appInvitations,
    IOptions<AuthSettings> options,
    TimeProvider timeProvider,
    IUnitOfWork unitOfWork) : ICommandHandler<CreateAppAdminCommand, Guid>
{
    private readonly AuthSettings _settings = options.Value;

    public async Task<Guid> Handle(
        CreateAppAdminCommand request,
        CancellationToken ct = default)
    {
        // Roles of the app must be seeded first
        var roleId = await roleReadService.FindIdByCodeAsync(
            request.AppId,
            StaticRoleCodes.SystemAdmin,
            ct)
            ?? throw new BadRequestException("The roles of this app are not seeded yet.");

        var email = Email.Create(request.Email.Trim().ToLowerInvariant());
        var username = Account.NormalizeUsername(email.Value);

        var exists = await accountReadService.ExistsAsync(
            username,
            email.Value,
            ct);
        if (exists)
            return await InviteExistingAsync(
                username,
                request.AppId,
                roleId,
                ct);

        return await InviteNewAsync(
            email,
            request.Name,
            request.AppId,
            roleId,
            ct);
    }

    /// <summary>
    /// Creates the account of an invited admin
    /// </summary>
    /// <param name="email">Email of the admin</param>
    /// <param name="name">Display name, may be empty</param>
    /// <param name="appId">App the admin manages</param>
    /// <param name="roleId">Admin role of the app</param>
    /// <returns>Id of the account</returns>
    private async Task<Guid> InviteNewAsync(
        Email email,
        string name,
        Guid appId,
        Guid roleId,
        CancellationToken ct)
    {
        var username = Account.NormalizeUsername(email.Value);
        var id = Guid.CreateVersion7();
        var token = invitationSender.NewToken();
        var tokenHash = emailVerificationService.HashCode(token);
        var expiresAt = GetExpiry();

        // The admin sets the real password when accepting the invitation
        var placeholderPassword = passwordService.Hash($"{Guid.NewGuid():N}{Guid.NewGuid():N}");
        var account = Account.Create(
            id,
            username,
            email,
            placeholderPassword,
            AccountStatus.Invited);
        account.IssueEmailVerification(tokenHash, expiresAt);
        account.AssignRole(roleId);

        var displayName = string.IsNullOrWhiteSpace(name)
            ? username.Split('@')[0]
            : name.Trim();
        var user = User.Create(
            id,
            username,
            displayName,
            UserType.Employee,
            UserStatus.PendingVerification);

        await unitOfWork.ExecuteTransactionAsync(
            async () =>
            {
                await accountWriteService.AddAsync(account, ct);
                await userWriteService.AddAsync(user, ct);
                await appInvitations.LinkAsync(
                    id,
                    [appId],
                    tokenHash,
                    expiresAt,
                    ct);
                await unitOfWork.SaveChangesAsync(ct);
            },
            ct: ct);

        var message = new InvitationMessage(
            id,
            email.Value,
            token,
            appId,
            HasAccount: false);
        await invitationSender.SendAsync(message, ct);

        return id;
    }

    /// <summary>
    /// Makes an existing account an admin of the app and invites it when needed
    /// </summary>
    /// <remarks>
    /// An invitation not accepted yet is sent again. An active account is only
    /// invited when it cannot use the app yet.
    /// </remarks>
    /// <param name="username">Normalized name of the existing account</param>
    /// <param name="appId">App the admin manages</param>
    /// <param name="roleId">Admin role of the app</param>
    /// <returns>Id of the account</returns>
    private async Task<Guid> InviteExistingAsync(
        string username,
        Guid appId,
        Guid roleId,
        CancellationToken ct)
    {
        var account = await accountReadService.FindByLoginAsync(username, ct);
        if (account?.Status is not (AccountStatus.Invited or AccountStatus.Active))
            throw new ConflictException("This account cannot be invited.");

        var roles = await accountReadService.GetRolesAsync(account.Id, ct);
        var isAdmin = roles.Any(x => x.Id == roleId);
        var token = invitationSender.NewToken();
        var tokenHash = emailVerificationService.HashCode(token);
        var expiresAt = GetExpiry();
        var count = 0;

        await unitOfWork.ExecuteTransactionAsync(
            async () =>
            {
                count = await appInvitations.LinkAsync(
                    account.Id,
                    [appId],
                    tokenHash,
                    expiresAt,
                    ct);
                await unitOfWork.SaveChangesAsync(ct);
            },
            ct: ct);

        var isInvited = account.Status == AccountStatus.Invited;
        var isAlreadyAdmin = !isInvited && isAdmin && count == 0;
        if (isAlreadyAdmin)
            throw new ConflictException("This email is already an admin of this app.");

        if (!isAdmin)
            await accountWriteService.ChangeRolesAsync(
                account.Id,
                [roleId],
                [],
                ct);

        // One token has to open everything that is still waiting
        if (isInvited)
        {
            await accountWriteService.IssueEmailVerificationAsync(
                account.Id,
                tokenHash,
                expiresAt,
                ct);
            await appInvitations.ReissueAsync(
                account.Id,
                tokenHash,
                expiresAt,
                ct);
        }

        if (!isInvited && count == 0) return account.Id;

        var message = new InvitationMessage(
            account.Id,
            account.Email.Value,
            token,
            appId,
            HasAccount: !isInvited);
        await invitationSender.SendAsync(message, ct);

        return account.Id;
    }

    private DateTime GetExpiry()
        => timeProvider.GetUtcNow().UtcDateTime.Add(_settings.InvitationLifetime);
}
