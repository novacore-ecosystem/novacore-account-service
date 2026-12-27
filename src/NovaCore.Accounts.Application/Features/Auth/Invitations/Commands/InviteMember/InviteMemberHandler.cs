using Microsoft.Extensions.Options;

using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Roles;
using NovaCore.Accounts.Application.Abstractions.Persistence.Users;
using NovaCore.Accounts.Application.Abstractions.Security;
using NovaCore.Accounts.Application.Abstractions.Settings;
using NovaCore.Accounts.Application.Abstractions.Verification;
using NovaCore.Accounts.Domain.Auth.Accounts;
using NovaCore.Accounts.Domain.Auth.Enums;
using NovaCore.Accounts.Domain.Users;
using NovaCore.Accounts.Domain.Users.Enums;
using NovaCore.BuildingBlock.Application.Abstractions.Security;
using NovaCore.BuildingBlock.Domain.ValueObjects;

namespace NovaCore.Accounts.Application.Features.Auth.Invitations.Commands.InviteMember;

public sealed class InviteMemberHandler(
    IAccountReadService accountReadService,
    IAccountWriteService accountWriteService,
    IUserWriteService userWriteService,
    IRoleReadService roleReadService,
    IPrivilegeGuard privilegeGuard,
    IPasswordService passwordService,
    IEmailVerificationService emailVerificationService,
    IInvitationSender invitationSender,
    AppInvitations appInvitations,
    ICurrentApp currentApp,
    IOptions<AuthSettings> options,
    TimeProvider timeProvider,
    IUnitOfWork unitOfWork) : ICommandHandler<InviteMemberCommand, Guid>
{
    private const string _alreadyInTeam = "This email is already in the team.";

    private readonly AuthSettings _settings = options.Value;

    public async Task<Guid> Handle(
        InviteMemberCommand request,
        CancellationToken ct = default)
    {
        var email = Email.Create(request.Email.Trim().ToLowerInvariant());
        var username = Account.NormalizeUsername(email.Value);

        var exists = await accountReadService.ExistsAsync(
            username,
            email.Value,
            ct);
        var existing = exists
            ? await accountReadService.FindByLoginAsync(username, ct)
            : null;
        var isBlocked = exists && existing?.Status != AccountStatus.Active;
        if (isBlocked)
            throw new ConflictException(_alreadyInTeam);

        var roleIds = request.RoleIds.Distinct().ToArray();
        await privilegeGuard.EnsureCanAssignRolesAsync(roleIds, ct);
        await EnsureRolesGrantableAsync(roleIds, ct);
        var appIds = await GetInvitedAppsAsync(roleIds, ct);

        if (existing is not null)
            return await InviteExistingAsync(
                existing,
                roleIds,
                appIds,
                ct);

        return await InviteNewAsync(
            email,
            request.Name,
            roleIds,
            appIds,
            ct);
    }

    /// <summary>
    /// Creates the account of an invited person
    /// </summary>
    /// <param name="email">Email of the person</param>
    /// <param name="name">Display name, may be empty</param>
    /// <param name="roleIds">Roles to give</param>
    /// <param name="appIds">Apps of the invitation</param>
    /// <returns>Id of the account</returns>
    private async Task<Guid> InviteNewAsync(
        Email email,
        string name,
        Guid[] roleIds,
        Guid[] appIds,
        CancellationToken ct)
    {
        var username = Account.NormalizeUsername(email.Value);
        var id = Guid.CreateVersion7();
        var token = invitationSender.NewToken();
        var tokenHash = emailVerificationService.HashCode(token);
        var expiresAt = GetExpiry();

        // The invited person sets the real password when accepting
        var placeholderPassword = passwordService.Hash($"{Guid.NewGuid():N}{Guid.NewGuid():N}");
        var account = Account.Create(
            id,
            username,
            email,
            placeholderPassword,
            AccountStatus.Invited);
        account.IssueEmailVerification(tokenHash, expiresAt);

        foreach (var roleId in roleIds)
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
                    appIds,
                    tokenHash,
                    expiresAt,
                    ct);
                await unitOfWork.SaveChangesAsync(ct);
            },
            ct: ct);

        await SendAsync(
            account,
            token,
            hasAccount: false,
            ct);

        return id;
    }

    /// <summary>
    /// Invites an account that already exists to apps it cannot use yet
    /// </summary>
    /// <param name="account">Existing account</param>
    /// <param name="roleIds">Roles to give</param>
    /// <param name="appIds">Apps of the invitation</param>
    /// <returns>Id of the account</returns>
    private async Task<Guid> InviteExistingAsync(
        Account account,
        Guid[] roleIds,
        Guid[] appIds,
        CancellationToken ct)
    {
        await privilegeGuard.EnsureCanModifyAccountAsync(account.Id, ct);

        var token = invitationSender.NewToken();
        var tokenHash = emailVerificationService.HashCode(token);
        var expiresAt = GetExpiry();
        var held = await accountReadService.GetRolesAsync(account.Id, ct);
        var grant = roleIds
            .Except(held.Select(x => x.Id))
            .ToArray();

        await unitOfWork.ExecuteTransactionAsync(
            async () =>
            {
                var count = await appInvitations.LinkAsync(
                    account.Id,
                    appIds,
                    tokenHash,
                    expiresAt,
                    ct);
                if (count == 0)
                    throw new ConflictException(_alreadyInTeam);

                await unitOfWork.SaveChangesAsync(ct);
            },
            ct: ct);

        if (grant.Length > 0)
            await accountWriteService.ChangeRolesAsync(
                account.Id,
                grant,
                [],
                ct);

        await SendAsync(
            account,
            token,
            hasAccount: true,
            ct);

        return account.Id;
    }

    /// <summary>
    /// Lists the apps of the roles plus the app the invitation is made from
    /// </summary>
    /// <param name="roleIds">Roles to give</param>
    /// <returns>A collection of app ids</returns>
    private async Task<Guid[]> GetInvitedAppsAsync(
        Guid[] roleIds,
        CancellationToken ct)
    {
        var roleApps = await roleReadService.GetAppIdsAsync(roleIds, ct);
        var appId = await currentApp.GetAppIdAsync(ct);

        return appId is { } current
            ? [.. roleApps.Append(current).Distinct()]
            : roleApps;
    }

    private DateTime GetExpiry()
        => timeProvider.GetUtcNow().UtcDateTime.Add(_settings.InvitationLifetime);

    private async Task SendAsync(
        Account account,
        string token,
        bool hasAccount,
        CancellationToken ct)
    {
        var appId = await currentApp.GetAppIdAsync(ct);
        var message = new InvitationMessage(
            account.Id,
            account.Email.Value,
            token,
            appId,
            hasAccount);

        await invitationSender.SendAsync(message, ct);
    }

    /// <summary>
    /// Fails unless the caller may grant every permission of the chosen roles
    /// </summary>
    /// <param name="roleIds">Role ids chosen</param>
    private async Task EnsureRolesGrantableAsync(
        Guid[] roleIds,
        CancellationToken ct)
    {
        List<string> permissions = [];

        foreach (var roleId in roleIds)
        {
            var role = await roleReadService.GetDetailAsync(roleId, ct)
                ?? throw new NotFoundException("Role", roleId);
            permissions.AddRange(role.Permissions);
        }

        await privilegeGuard.EnsureCanGrantAsync(
            [.. permissions.Distinct()],
            ct);
    }
}
