namespace NovaCore.Accounts.UnitTests.Application;

internal sealed class PassThroughTenantScope : ITenantPermissionScope
{
    public Task<string[]> FindOutsideAsync(
        IReadOnlyCollection<string> permissionKeys,
        CancellationToken ct = default) => Task.FromResult<string[]>([]);

    public Task<string[]> LimitAsync(
        IReadOnlyCollection<string> permissionKeys,
        CancellationToken ct = default) => Task.FromResult<string[]>([.. permissionKeys]);
}
