using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;

namespace NovaCore.Accounts.Persistence.Contexts.Auth.Accounts.Repositories;

public sealed class AccountRepo(AccountsDbContext context)
    : AccountsBaseRepository<Account>(context), IAccountRepository
{
    public async Task UpdateWithPasswordHistoryAsync(
        Guid id,
        Action<Account> change,
        CancellationToken ct = default)
    {
        await UpdateAsync(
            id,
            query => query.Include(x => x.PasswordHistories),
            change,
            ct);
    }

    public async Task UpdateWithRolesAsync(
        Guid id,
        Action<Account> change,
        CancellationToken ct = default)
    {
        await UpdateAsync(
            id,
            query => query.Include(x => x.Roles),
            change,
            ct);
    }

    public async Task BumpAuthVersionOfRoleHoldersAsync(
        Guid roleId,
        CancellationToken ct = default)
    {
        var holderIds = _dbContext.Set<AccountRole>()
            .Where(x => x.RoleId == roleId)
            .Select(x => x.AccountId);

        await _dbContext.Accounts
            .Where(x => holderIds.Contains(x.Id))
            .ExecuteUpdateAsync(
                set => set.SetProperty(x => x.AuthVersion, x => x.AuthVersion + 1),
                ct);
    }
}
