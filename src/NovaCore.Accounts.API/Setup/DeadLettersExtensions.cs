using System.Text.Json.Serialization;
using System.Text;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using NovaCore.BuildingBlock.Grpc.Interceptors;
using NovaCore.BuildingBlock.Web.DeadLetters;
using NovaCore.BuildingBlock.Web.DeadLetters.Configuration;
using NovaCore.BuildingBlock.Grpc.Server;
using NovaCore.Accounts.API.Tenancy;
using NovaCore.BuildingBlock.MultiTenancy.Web;
using NovaCore.BuildingBlock.Web.Cors;
using NovaCore.BuildingBlock.Web.CurrentUser;
using NovaCore.Accounts.Infrastructure.Security.Jwt;
using NovaCore.BuildingBlock.Web.ExceptionHandling;
using NovaCore.BuildingBlock.Web.HealthChecks;
using NovaCore.BuildingBlock.Web.Audit;
using NovaCore.BuildingBlock.Web.Swagger;
using NovaCore.BuildingBlock.Web.Swagger.Configuration;
using static NovaCore.Accounts.API.DependencyInjection;

namespace NovaCore.Accounts.API.Setup;

internal static class DeadLettersExtensions
{
    /// <summary>
    /// Exposes events that kept failing, to read them and run them again
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <returns>The same collection</returns>
    internal static IServiceCollection AddDeadLetters(
        this IServiceCollection services)
    {
        var read = new DeadLetterEndpoint
        {
            Protect = builder => builder.RequirePermissions(
                AccountsPermissions.DeadLetter.View),
        };
        var retry = new DeadLetterEndpoint
        {
            Protect = builder => builder.RequirePermissions(
                AccountsPermissions.DeadLetter.Retry),
        };
        var options = new DeadLetterEndpointOptions
        {
            Search = read,
            Count = read,
            Get = read,
            Retry = retry,
            RetryMany = retry,
            RetryAll = retry,
        };
        services.AddDeadLetterEndpoints(options);

        return services;
    }
}
