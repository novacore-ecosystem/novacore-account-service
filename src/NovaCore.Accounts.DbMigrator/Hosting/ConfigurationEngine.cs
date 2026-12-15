using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

using NovaCore.BuildingBlock.Infrastructure.Security;
using NovaCore.BuildingBlock.Vault;
using NovaCore.BuildingBlock.Vault.Configuration;
using NovaCore.Accounts.Persistence;

namespace NovaCore.Accounts.DbMigrator.Hosting;

/// <summary>
/// Composes configuration and services of the migrator.
/// </summary>
public static class ConfigurationEngine
{
    /// <summary>
    /// Loads settings files, environment variables and Vault.
    /// </summary>
    /// <param name="environmentName">Environment name</param>
    /// <returns>The configuration</returns>
    public static async Task<IConfiguration> BuildConfigurationAsync(string environmentName)
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile(
                "appsettings.json",
                optional: true,
                reloadOnChange: false)
            .AddJsonFile(
                $"appsettings.{environmentName}.json",
                optional: true,
                reloadOnChange: false)
            .AddEnvironmentVariables()
            // Personal secret files come after environment variables, so they always win
            .AddJsonFile(
                "appsettings.secret.json",
                optional: true,
                reloadOnChange: false)
            .AddJsonFile(
                $"appsettings.{environmentName}.secret.json",
                optional: true,
                reloadOnChange: false);
        var vault = builder.Build().GetSection("Vault").Get<VaultOptions>() ?? new();
        await builder.AddVaultSecretsAsync(vault);

        return builder.Build();
    }

    /// <summary>
    /// Registers what migration and seeding need.
    /// </summary>
    /// <param name="configuration">Configuration</param>
    /// <returns>The collection</returns>
    public static IServiceCollection BuildServices(IConfiguration configuration)
    {
        var services = new ServiceCollection();
        services.AddLogging(logging => logging.AddConsole().SetMinimumLevel(LogLevel.Information));
        services.AddPasswordService();
        services.AddPersistence(configuration);

        return services;
    }
}
