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

internal static class SecurityExtensions
{
    /// <summary>
    /// Registers password hashing and token issuing
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    internal static IServiceCollection AddSecurity(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddOptions<JwtSettings>()
            .Bind(configuration.GetSection(JwtSettings.Section))
            .Validate(
                HasSigningSettings,
                "Jwt needs SecretKey of at least 32 characters, Issuer and Audience.")
            .ValidateOnStart();
        services
            .AddOptions<AuthSettings>()
            .Bind(configuration.GetSection(AuthSettings.Section))
            .Validate(
                HasValidLimits,
                "Auth needs positive lifetimes, intervals and failure limits.")
            .ValidateOnStart();

        services.AddSingleton<IAccessTokenIssuer, JwtAccessTokenIssuer>();
        services.AddSingleton<IRefreshTokenFactory, RefreshTokenFactory>();
        services
            .AddOptions<RootClientSettings>()
            .Bind(configuration.GetSection(RootClientSettings.Section));
        var hasCachedClientSettings = services.Any(
            d => d.ServiceType == typeof(IClientSettingsReader<ClientSettings>));
        services.AddScoped<ClientSettingsReader>();
        if (hasCachedClientSettings)
            services.AddScoped<CachedClientSettingsReader>();

        services.AddScoped<IClientSettingsReader>(sp => new ConfiguredClientSettingsReader(
            hasCachedClientSettings
                ? sp.GetRequiredService<CachedClientSettingsReader>()
                : sp.GetRequiredService<ClientSettingsReader>(),
            sp.GetRequiredService<IOptions<RootClientSettings>>()));
        services.AddPasswordService();
        services.AddSingleton<IAuthAttemptGuard, AuthAttemptGuard>();

        return services;
    }

    /// <summary>
    /// Whether the signing settings are complete
    /// </summary>
    /// <param name="settings">JWT settings</param>
    /// <returns>True when complete</returns>
    private static bool HasSigningSettings(JwtSettings settings)
        => settings.SecretKey.Length >= 32
            && !string.IsNullOrWhiteSpace(settings.Issuer)
            && !string.IsNullOrWhiteSpace(settings.Audience);

    /// <summary>
    /// Whether the limits are positive
    /// </summary>
    /// <param name="settings">Auth settings</param>
    /// <returns>True when positive</returns>
    private static bool HasValidLimits(AuthSettings settings)
        => settings.RefreshTokenLifetime > TimeSpan.Zero
            && settings.LoginMaxFailures > 0
            && settings.LoginLockDuration > TimeSpan.Zero
            && settings.CodeMaxFailures > 0
            && settings.CodeLockDuration > TimeSpan.Zero
            && settings.CodeResendInterval > TimeSpan.Zero
            && settings.EmailVerificationLifetime > TimeSpan.Zero;
}
