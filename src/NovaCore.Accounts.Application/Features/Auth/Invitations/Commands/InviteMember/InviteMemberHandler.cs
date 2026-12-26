using Microsoft.Extensions.Options;

using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Roles;
using NovaCore.Accounts.Application.Abstractions.Persistence.Users;
using NovaCore.Accounts.Application.Abstractions.Security;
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
    IOptions<AuthSettings> options,
    TimeProvider timeProvider,
    IUnitOfWork unitOfWork) : ICommandHandler<InviteMemberCommand, Guid>
{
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
        if (exists)
            throw new ConflictException("This email is already in the team.");

        var roleIds = request.RoleIds.Distinct().ToArray();
        await privilegeGuard.EnsureCanAssignRolesAsync(roleIds, ct);
        await EnsureRolesGrantableAsync(roleIds, ct);

        var id = Guid.CreateVersion7();
        var now = timeProvider.GetUtcNow().UtcDateTime;
        var code = emailVerificationService.NewCode();

        // The invited person sets the real password when accepting
        var placeholderPassword = passwordService.Hash($"{Guid.NewGuid():N}{Guid.NewGuid():N}");
        var account = Account.Create(
            id,
            username,
            email,
            placeholderPassword,
            AccountStatus.Invited);
        account.IssueEmailVerification(
            emailVerificationService.HashCode(code),
            now.Add(_settings.InvitationLifetime));

        foreach (var roleId in roleIds)
            account.AssignRole(roleId);

        var displayName = string.IsNullOrWhiteSpace(request.Name)
            ? username.Split('@')[0]
            : request.Name.Trim();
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
                await unitOfWork.SaveChangesAsync(ct);
            },
            ct: ct);

        await emailVerificationService.SendAsync(
            email.Value,
            code,
            ct);

        return id;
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
