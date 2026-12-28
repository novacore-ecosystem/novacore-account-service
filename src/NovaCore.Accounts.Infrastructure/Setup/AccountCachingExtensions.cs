using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using NovaCore.Accounts.Application.Abstractions.Caching;
using NovaCore.Accounts.Application.Abstractions.Security;
using NovaCore.Accounts.Application.Abstractions.Settings;
using NovaCore.Accounts.Application.Abstractions.Verification;
using NovaCore.Accounts.Infrastructure.Caching;
using NovaCore.Accounts.Infrastructure.Messaging;
using NovaCore.Accounts.Infrastructure.Security;
using NovaCore.Accounts.Infrastructure.Security.Jwt;
using NovaCore.Accounts.Infrastructure.Settings;
using NovaCore.Accounts.Infrastructure.Tenancy;
using NovaCore.Accounts.Infrastructure.Verification;
using NovaCore.BuildingBlock.Caching.Redis.DependencyInjection;
using NovaCore.BuildingBlock.Infrastructure.Extensions;
using NovaCore.BuildingBlock.Infrastructure.Security;
using NovaCore.BuildingBlock.MultiTenancy.Grpc.ClientSettings;
using static NovaCore.Accounts.Infrastructure.DependencyInjection;

namespace NovaCore.Accounts.Infrastructure.Setup;

internal static class AccountCachingExtensions
{
    /// <summary>
    /// Registers the account snapshot and protected subject caches
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    internal static IServiceCollection AddAccountCaching(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<AccountCacheSettings>(
            configuration.GetSection(AccountCacheSettings.Section));
        services.AddScoped<IAccountSnapshotCache, AccountSnapshotCache>();
        services.AddScoped<IProtectedSubjects, ProtectedSubjects>();
        services.AddScoped<ICurrentApp, CurrentApp>();
        services.AddScoped<ITokenVersionService, TokenVersionService>();
        services.AddScoped<TokenVersionValidator>();
        services.AddScoped<ITenantPermissionScope, TenantPermissionScope>();

        return services;
    }
}
