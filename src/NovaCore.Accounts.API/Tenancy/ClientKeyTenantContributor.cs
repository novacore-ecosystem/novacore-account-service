using Microsoft.Extensions.DependencyInjection.Extensions;

using NovaCore.Accounts.Application.Abstractions.Settings;
using NovaCore.BuildingBlock.MultiTenancy.Web.Contributors;
using NovaCore.BuildingBlock.SharedKernel.Constants;

namespace NovaCore.Accounts.API.Tenancy;

/// <summary>
/// Reads the tenant from the client key a sign-in request carries
/// </summary>
/// <remarks>
/// A sign-in has no token yet, so the tenant comes from the client settings.
/// A key without a tenant, or no key, means the host.
/// </remarks>
public sealed class ClientKeyTenantContributor : ITenantResolveContributor
{
    public string? Resolve(HttpContext context)
    {
        var clientKey = context.Request.Headers[HeaderKeyConstant.TenantClientKey];
        if (string.IsNullOrWhiteSpace(clientKey)) return null;

        var reader = context.RequestServices
            .GetRequiredService<IClientSettingsReader>();
        var settings = reader
            .GetAsync(clientKey.ToString(), context.RequestAborted)
            .GetAwaiter()
            .GetResult();

        return settings.TenantId?.ToString();
    }
}

public static class ClientKeyTenantExtensions
{
    /// <summary>
    /// Adds the client key to the ways a tenant is resolved
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <returns>The same collection</returns>
    public static IServiceCollection AddClientKeyTenantResolution(
        this IServiceCollection services)
    {
        services.TryAddEnumerable(
            ServiceDescriptor.Singleton<
                ITenantResolveContributor,
                ClientKeyTenantContributor>());

        return services;
    }
}
