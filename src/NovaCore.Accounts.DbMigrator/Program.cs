using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

using NovaCore.BuildingBlock.Migration;
using NovaCore.Accounts.DbMigrator.Hosting;
using NovaCore.Accounts.Persistence.Engine;

var environmentName = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") ?? "Development";
var configuration = ConfigurationEngine.BuildConfiguration(environmentName);
var services = ConfigurationEngine.BuildServices(configuration);
services.AddMigration(
    new ConfigurationMigrationSettings(configuration),
    workflow => workflow.OnBefore = (context, ct) =>
        context.Services
            .GetRequiredService<AccountsDbContext>()
            .Database
            .MigrateAsync(ct),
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
