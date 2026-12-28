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

using NovaCore.Accounts.Persistence.Setup;

namespace NovaCore.Accounts.Persistence;

public static class DependencyInjection
{
    /// <summary>
    /// Registers database access
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    public static IServiceCollection AddPersistence(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddDatabaseContext(configuration)
            .AddRepositories()
            .AddPersistenceServices()
            .AddUnitOfWork()
            .AddAuditHierarchy();

        return services;
    }

    /// <summary>
    /// Traces database calls
    /// </summary>
    /// <param name="builder">Tracer builder</param>
    /// <returns>The same builder</returns>
    public static TracerProviderBuilder AddPersistenceTracing(
        this TracerProviderBuilder builder)
    {
        return builder.AddNpgsql();
    }
}
