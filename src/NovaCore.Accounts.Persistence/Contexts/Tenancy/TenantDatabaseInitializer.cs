using NovaCore.Accounts.Application.Abstractions.Tenancy;

namespace NovaCore.Accounts.Persistence.Contexts.Tenancy;

public sealed class TenantDatabaseInitializer(AccountsDbContext dbContext)
    : ITenantDatabaseInitializer, IPersistenceService
{
    public async Task MigrateAsync(CancellationToken ct = default)
    {
        await dbContext.Database.MigrateAsync(ct);
    }
}
