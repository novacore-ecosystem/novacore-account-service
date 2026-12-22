using NovaCore.Accounts.Application.Abstractions.Tenancy;
using NovaCore.Accounts.Infrastructure.Tenancy;
using Microsoft.Extensions.DependencyInjection;

using NovaCore.BuildingBlock.Migration;
using NovaCore.Accounts.DbMigrator.Hosting;

var environmentName = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") ?? "Development";
var configuration = ConfigurationEngine.BuildConfiguration(environmentName);
var services = ConfigurationEngine.BuildServices(configuration);
services.AddMigration(
    new ConfigurationMigrationSettings(configuration),
    workflow => workflow.OnBefore = async (context, ct) =>
    {
        // The host and every tenant database carry the same tables
        var tenantRunner = context.Services.GetRequiredService<ITenantRunner>();
        var tenantIds = await tenantRunner.ListAsync(ct);
        foreach (var tenantId in tenantIds)
        {
            await tenantRunner.RunAsync(
                tenantId,
                (scope, token) => scope
                    .GetRequiredService<ITenantDatabaseInitializer>()
                    .MigrateAsync(token),
                ct);
        }
    },
    typeof(Program).Assembly);

await using var provider = services.BuildServiceProvider();
var logger = provider.GetRequiredService<ILogger<Program>>();
logger.LogInformation("Accounts.DbMigrator starting (environment: {Environment})",
    environmentName);

if (!await provider.RunMigrationsAsync())
{
    logger.LogCritical("Accounts.DbMigrator failed");
    return 1;
}

logger.LogInformation("Accounts.DbMigrator completed");
return 0;
