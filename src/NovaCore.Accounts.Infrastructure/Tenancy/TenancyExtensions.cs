using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using NovaCore.BuildingBlock.Infrastructure.Security.Encryption;
using NovaCore.BuildingBlock.MultiTenancy;
using NovaCore.BuildingBlock.MultiTenancy.Configuration;
using NovaCore.Accounts.Application.Abstractions.Settings;
using NovaCore.BuildingBlock.MultiTenancy.Grpc;
using NovaCore.BuildingBlock.MultiTenancy.Grpc.Configuration;

namespace NovaCore.Accounts.Infrastructure.Tenancy;

public static class TenancyExtensions
{
    private const string _serviceName = "account-service";

    /// <summary>
    /// Is tenant mode switched on
    /// </summary>
    /// <param name="configuration">Configuration</param>
    /// <returns>True when tenant databases are served</returns>
    public static bool IsTenancyEnabled(
        this IConfiguration configuration)
        => configuration
            .GetSection(TenancySettings.Section)
            .Get<TenancySettings>()?.Enabled == true;

    /// <summary>
    /// Registers multi-tenancy; call it before anything that opens a tenant database
    /// </summary>
    /// <remarks>
    /// Disabled serves the host database only. Enabled serves the host database
    /// when no tenant is resolved and the tenant database otherwise.
    /// </remarks>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    public static IServiceCollection AddTenancy(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var section = configuration.GetSection(TenancySettings.Section);
        var settings = section.Get<TenancySettings>() ?? new();
        services.Configure<TenancySettings>(section);

        var options = new MultiTenancyOptions
        {
            ServiceName = _serviceName,
            Mode = settings.Enabled
                ? TenantMode.Optional
                : TenantMode.HostOnly,
        };
        services.AddMultiTenancy(options);
        services.AddSingleton<ITenantRunner, TenantRunner>();

        if (settings.Enabled)
            services.AddTenantStore(configuration, settings);

        return services;
    }

    /// <summary>
    /// Reads tenants from the tenant service
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <param name="settings">Tenancy settings</param>
    private static void AddTenantStore(
        this IServiceCollection services,
        IConfiguration configuration,
        TenancySettings settings)
    {
        var key = SecretCipher.ParseKey(
            configuration["Encryption:DistributionKey"]);
        var options = new GrpcTenantStoreOptions
        {
            Address = settings.TenantServiceAddress,
            ServiceKey = settings.ServiceKey,
            DecryptSecret = cipher => SecretCipher.Decrypt(cipher, key),
        };
        services.AddGrpcTenantStore(options);
        services.AddCachedClientSettings<ClientSettings>();
    }
}
