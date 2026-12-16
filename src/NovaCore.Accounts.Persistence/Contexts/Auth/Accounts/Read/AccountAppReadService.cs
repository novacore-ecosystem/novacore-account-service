using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.Accounts.Persistence.Engine;
using NovaCore.BuildingBlock.Persistence;

namespace NovaCore.Accounts.Persistence.Contexts.Auth.Accounts.Read;

public sealed class AccountAppReadService(
    AccountsDbContext dbContext) : IAccountAppReadService, IPersistenceService
{
    public async Task<AccountApp?> FindAsync(
        Guid accountId,
        Guid appId,
        CancellationToken ct = default)
    {
        return await dbContext.AccountApps
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.AccountId == accountId && x.AppId == appId,
                ct);
    }
}
