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

internal static class CorsExtensions
{
    /// <summary>
    /// Allows the configured browser origins; none means no cross-origin access
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    internal static IServiceCollection AddCors(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var origins = GetAllowedOrigins(configuration);

        return origins.Length == 0
            ? services.AddCors()
            : services.AddCorsPolicy(CorsPolicy, origins);
    }
}
