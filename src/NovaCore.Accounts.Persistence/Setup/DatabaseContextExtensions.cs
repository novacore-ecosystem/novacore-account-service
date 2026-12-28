using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NovaCore.BuildingBlock.Application.Abstractions.Persistence;
using NovaCore.BuildingBlock.Application.Extensions;
using NovaCore.BuildingBlock.Persistence.Audit;
using NovaCore.BuildingBlock.MultiTenancy.Ef;
using NovaCore.BuildingBlock.MultiTenancy.Ef.Configuration;
using NovaCore.BuildingBlock.Persistence.Ef.PostgreSql;
using NovaCore.Accounts.Persistence.Engine.UnitOfWork;
using Npgsql;
using OpenTelemetry.Trace;
using static NovaCore.Accounts.Persistence.DependencyInjection;

namespace NovaCore.Accounts.Persistence.Setup;

internal static class DatabaseContextExtensions
{
    /// <summary>
    /// Registers the context that follows the current tenant
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    internal static IServiceCollection AddDatabaseContext(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection is not configured.");
        var options = new TenantDbOptions
        {
            HostConnectionString = connectionString,
        };

        services.AddTenantDbContext<AccountsDbContext>(options);

        return services;
    }
}
