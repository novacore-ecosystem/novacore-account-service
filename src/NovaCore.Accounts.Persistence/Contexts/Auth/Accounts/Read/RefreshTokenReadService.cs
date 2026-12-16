using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.Accounts.Persistence.Engine;
using NovaCore.BuildingBlock.Persistence;

namespace NovaCore.Accounts.Persistence.Contexts.Auth.Accounts.Read;

public sealed class RefreshTokenReadService(
    AccountsDbContext dbContext) : IRefreshTokenReadService, IPersistenceService
{
    public async Task<RefreshToken?> FindByHashAsync(
        string hash,
        CancellationToken ct = default)
    {
        return await dbContext.RefreshTokens
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.TokenHash == hash, ct);
    }
}
