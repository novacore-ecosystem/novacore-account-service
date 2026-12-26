using System.Text.Json;

using NovaCore.Accounts.Application.Abstractions.Security;
using NovaCore.BuildingBlock.MultiTenancy.Context;
using NovaCore.BuildingBlock.MultiTenancy.Settings;
using Microsoft.Extensions.DependencyInjection;
using PlatformPermissions = NovaCore.BuildingBlock.SharedKernel.Constants.Permissions;

namespace NovaCore.Accounts.Infrastructure.Tenancy;

/// <summary>
/// Reads the permission scope of the current tenant from its settings
/// </summary>
/// <remarks>
/// The tenant publishes the scope as two reserved settings: a switch and a JSON array of keys.
/// An unknown tenant has no settings and is limited by nothing.
/// </remarks>
public sealed class TenantPermissionScope(
    ICurrentTenant currentTenant,
    IServiceProvider serviceProvider) : ITenantPermissionScope
{
    private const string _enabledKey = "Permissions:Boundary:Enabled";
    private const string _keysKey = "Permissions:Boundary:Keys";

    public async Task<string[]> FindOutsideAsync(
        IReadOnlyCollection<string> permissionKeys,
        CancellationToken ct = default)
    {
        var allowed = await GetAllowedAsync(ct);
        if (allowed is null) return [];

        return [.. permissionKeys.Where(x => !allowed.Contains(x))];
    }

    public async Task<string[]> LimitAsync(
        IReadOnlyCollection<string> permissionKeys,
        CancellationToken ct = default)
    {
        var allowed = await GetAllowedAsync(ct);
        if (allowed is null) return [.. permissionKeys];

        return [.. permissionKeys.Where(x => x == PlatformPermissions.Root || allowed.Contains(x))];
    }

    /// <summary>
    /// Reads the allowed keys of the current tenant
    /// </summary>
    /// <returns>The keys, or null when nothing is limited</returns>
    private async Task<HashSet<string>?> GetAllowedAsync(CancellationToken ct)
    {
        var tenantKey = currentTenant.Configuration?.Key;
        var reader = serviceProvider.GetService<ITenantSettingReader>();
        if (tenantKey is null || reader is null) return null;

        var settings = await reader.GetAsync(tenantKey, ct);
        var isEnabled = settings.TryGetValue(_enabledKey, out var enabled)
            && enabled == "true";
        if (!isEnabled) return null;

        settings.TryGetValue(_keysKey, out var json);
        var keys = string.IsNullOrWhiteSpace(json)
            ? []
            : JsonSerializer.Deserialize<string[]>(json) ?? [];

        return [.. keys];
    }
}
