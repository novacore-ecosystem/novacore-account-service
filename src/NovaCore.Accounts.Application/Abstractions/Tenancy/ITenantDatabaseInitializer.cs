namespace NovaCore.Accounts.Application.Abstractions.Tenancy;

public interface ITenantDatabaseInitializer
{
    /// <summary>
    /// Applies pending schema migrations to the database of the current tenant
    /// </summary>
    Task MigrateAsync(CancellationToken ct = default);
}
