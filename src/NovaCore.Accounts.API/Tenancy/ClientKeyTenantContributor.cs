using Microsoft.Extensions.DependencyInjection.Extensions;

using NovaCore.Accounts.Application.Abstractions.Settings;
using NovaCore.Accounts.Infrastructure.Tenancy;
using NovaCore.BuildingBlock.MultiTenancy.Web.Contributors;
using NovaCore.BuildingBlock.SharedKernel.Constants;

namespace NovaCore.Accounts.API.Tenancy;

/// <summary>
/// Reads the tenant from the client key a sign-in request carries
/// </summary>
/// <remarks>
/// A sign-in has no token yet, so the tenant comes from the client settings.
/// A signed-in caller is bound to its token, so the key is ignored.
/// A key without a tenant, or no key, means the host.
/// </remarks>
public sealed class ClientKeyTenantContributor : ITenantResolveContributor
{
    public string? Resolve(HttpContext context)
    {
        var isSignedIn = context.User.Identity?.IsAuthenticated == true;
        if (isSignedIn) return null;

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

public static class AccountTenantResolutionExtensions
{
    /// <summary>
    /// Adds the ways a tenant is resolved, when tenancy is on
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    public static IServiceCollection AddAccountTenantResolution(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        if (!configuration.IsTenancyEnabled()) return services;

        services.TryAddEnumerable(
            ServiceDescriptor.Singleton<
                ITenantResolveContributor,
                ClaimTenantContributor>());
        services.TryAddEnumerable(
            ServiceDescriptor.Singleton<
                ITenantResolveContributor,
                ClientKeyTenantContributor>());

        return services;
    }
}
