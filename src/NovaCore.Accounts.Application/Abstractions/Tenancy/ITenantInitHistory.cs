namespace NovaCore.Accounts.Application.Abstractions.Tenancy;

public interface ITenantInitHistory
{
    /// <summary>
    /// Records the outcome of one initialization run
    /// </summary>
    /// <param name="tenantId">Tenant id</param>
    /// <param name="succeeded">Whether the run succeeded</param>
    /// <param name="error">Short reason when it failed</param>
    Task RecordAsync(
        Guid tenantId,
        bool succeeded,
        string? error,
        CancellationToken ct = default);

    /// <summary>
    /// Tells whether an initialization ever succeeded for the tenant
    /// </summary>
    /// <param name="tenantId">Tenant id</param>
    /// <returns>True when a run succeeded</returns>
    Task<bool> HasSucceededAsync(
        Guid tenantId,
        CancellationToken ct = default);

    /// <summary>
    /// Reads the last initialization run of a tenant
    /// </summary>
    /// <param name="tenantId">Tenant id</param>
    /// <returns>The run info, or null when none ran</returns>
    Task<TenantInitRunInfo?> GetAsync(
        Guid tenantId,
        CancellationToken ct = default);
}
