using NovaCore.Accounts.DbMigrator.Seeders.Accounts.Processors.SeedRootAccount;
using NovaCore.BuildingBlock.Application.Abstractions.Security;
using NovaCore.BuildingBlock.Migration.Execution;
using NovaCore.BuildingBlock.Migration.Seeders;

namespace NovaCore.Accounts.DbMigrator.Seeders.Accounts;

/// <summary>
/// Seeds the account that administers the platform
/// </summary>
public sealed class AccountSeeder(
    AccountsDbContext dbContext,
    IPasswordService passwordService,
    ILoggerFactory loggerFactory) : SeederBase<SeederOptions>
{
    public override string Name => AccountSeederKeys.Name;

    protected override async Task SeedAsync(
        SeedExecution execution,
        CancellationToken ct)
    {
        await RunProcessorAsync(
            new SeedRootAccountProcessor(
                dbContext,
                passwordService,
                loggerFactory.CreateLogger<SeedRootAccountProcessor>()),
            ct);
    }
}
