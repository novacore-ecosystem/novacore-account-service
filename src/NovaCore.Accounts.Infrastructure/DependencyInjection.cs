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

using NovaCore.Accounts.Infrastructure.Setup;

namespace NovaCore.Accounts.Infrastructure;

public static class DependencyInjection
{
    private const string _serviceName = "account-service";

    /// <summary>
    /// Registers external concerns of the API
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddAppLogger()
            .AddRedisCache(options => configuration
                .GetSection("Redis")
                .Bind(options))
            .AddSecurity(configuration)
            .AddEmailVerification(configuration)
            .AddAccountCaching(configuration)
            .AddMessaging(configuration, _serviceName);

        return services;
    }
}
