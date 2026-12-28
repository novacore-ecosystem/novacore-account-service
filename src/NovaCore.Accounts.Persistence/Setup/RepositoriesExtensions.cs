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

internal static class RepositoriesExtensions
{
    /// <summary>
    /// Registers repositories
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <returns>The same collection</returns>
    internal static IServiceCollection AddRepositories(
        this IServiceCollection services)
    {
        return services.AddScopedByInterface(
            typeof(IRepository<>),
            typeof(AccountsDbContext));
    }
}
