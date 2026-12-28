using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

using NovaCore.Accounts.Application.Abstractions.Security;
using NovaCore.Accounts.Application.Common.Security;
using NovaCore.Accounts.Application.Features.Auth.Invitations;
using NovaCore.BuildingBlock.Application;
using NovaCore.BuildingBlock.Application.Abstractions.Services;
using NovaCore.BuildingBlock.Application.Extensions;
using NovaCore.Accounts.Application.Features.Auth.Permissions.Services;

namespace NovaCore.Accounts.Application;

public static class DependencyInjection
{
    /// <summary>
    /// Registers the use cases
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <returns>The same collection</returns>
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;
        services.AddMediatR(config => config.RegisterServicesFromAssembly(assembly));
        services.AddValidatorsFromAssembly(assembly);
        services.AddApplicationBehaviors();
        services.AddScoped<IPrivilegeGuard, PrivilegeGuard>();
        services.AddScoped<AppInvitations>();
        services.AddScoped<OperatorRoleGrants>();
        services.AddScopedByInterface(typeof(IAppService), typeof(DependencyInjection));
        services.TryAddSingleton(TimeProvider.System);

        return services;
    }
}
