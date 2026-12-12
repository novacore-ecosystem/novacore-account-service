using Microsoft.EntityFrameworkCore.Design;

namespace NovaCore.Accounts.Persistence.Engine;

/// <summary>
/// Builds the context for EF design-time tools.
/// </summary>
public sealed class AccountsDbContextFactory : IDesignTimeDbContextFactory<AccountsDbContext>
{
    /// <summary>
    /// Creates a context without the application host.
    /// </summary>
    /// <param name="args">Tool arguments</param>
    /// <returns>The context</returns>
    public AccountsDbContext CreateDbContext(string[] args)
    {
        // Scaffolding never connects, so a placeholder is enough when the variable is unset
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
            ?? "Host=localhost;Database=accounts";

        var options = new DbContextOptionsBuilder<AccountsDbContext>()
            .UseNpgsql(connectionString)
            .UseSnakeCaseNamingConvention()
            .Options;

        return new AccountsDbContext(options);
    }
}
