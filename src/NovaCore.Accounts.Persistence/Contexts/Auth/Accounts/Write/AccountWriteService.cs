using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.Accounts.Persistence.Contexts.Auth.Accounts.Repositories;

namespace NovaCore.Accounts.Persistence.Contexts.Auth.Accounts.Write;

public sealed class AccountWriteService(
    IAccountRepository repository) : IAccountWriteService, IPersistenceService
{
    public async Task AddAsync(
        Account account,
        CancellationToken ct = default)
    {
        await repository.AddAsync(account, ct);
    }

    public async Task ChangeUsernameAsync(
        Guid id,
        string username,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            account => account.ChangeUsername(username),
            ct);
    }

    public async Task ChangePasswordAsync(
        Guid id,
        string passwordHash,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            query => query.Include(x => x.PasswordHistories),
            account => account.ChangePassword(passwordHash),
            ct);
    }

    public async Task ApproveAsync(
        Guid id,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            account => account.Approve(),
            ct);
    }

    public async Task SetDisabledAsync(
        Guid id,
        bool disabled,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            account =>
            {
                if (disabled)
                    account.Disable();
                else
                    account.Enable();
            },
            ct);
    }

    public async Task ChangeRolesAsync(
        Guid id,
        Guid[] grant,
        Guid[] revoke,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            query => query.Include(x => x.Roles),
            account =>
            {
                foreach (var roleId in revoke)
                    account.RemoveRole(roleId);

                foreach (var roleId in grant.Where(x => account.Roles.All(r => r.RoleId != x)))
                    account.AssignRole(roleId);
            },
            ct);
    }

    public async Task MarkDeletedAsync(
        Guid id,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            account => account.MarkDeleted(),
            ct);
    }

    public async Task IssueEmailVerificationAsync(
        Guid id,
        string codeHash,
        DateTime expiresAt,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            account => account.IssueEmailVerification(
                codeHash,
                expiresAt),
            ct);
    }

    public async Task<bool> ConfirmEmailAsync(
        Guid id,
        string codeHash,
        DateTime now,
        CancellationToken ct = default)
    {
        var confirmed = false;

        await repository.UpdateAsync(
            id,
            account => confirmed = account.TryConfirmEmail(
                codeHash,
                now),
            ct);

        return confirmed;
    }

    public async Task<bool> AcceptInvitationAsync(
        Guid id,
        string codeHash,
        string passwordHash,
        DateTime now,
        CancellationToken ct = default)
    {
        var accepted = false;

        await repository.UpdateAsync(
            id,
            account => accepted = account.TryAcceptInvitation(
                codeHash,
                passwordHash,
                now),
            ct);

        return accepted;
    }

    public async Task RequestEmailChangeAsync(
        Guid id,
        Email newEmail,
        string codeHash,
        DateTime expiresAt,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            account => account.RequestEmailChange(
                newEmail,
                codeHash,
                expiresAt),
            ct);
    }

    public async Task<bool> ConfirmEmailChangeAsync(
        Guid id,
        string codeHash,
        DateTime now,
        CancellationToken ct = default)
    {
        var changed = false;

        await repository.UpdateAsync(
            id,
            account => changed = account.TryConfirmEmailChange(
                codeHash,
                now),
            ct);

        return changed;
    }
}
