using NovaCore.BuildingBlock.Web.DeadLetters;
using NovaCore.Accounts.API.GrpcServices;
using NovaCore.Accounts.API.Tenancy;
using NovaCore.Accounts.Infrastructure.Tenancy;
using NovaCore.BuildingBlock.MultiTenancy.Web;
using NovaCore.BuildingBlock.Web.Cors;
using NovaCore.BuildingBlock.Web.ExceptionHandling;
using NovaCore.BuildingBlock.Web.Middleware;
using NovaCore.BuildingBlock.Web.Swagger;

namespace NovaCore.Accounts.API;

public static class ApplicationPipeline
{
    /// <summary>
    /// Configures the request pipeline
    /// </summary>
    /// <param name="app">Web application</param>
    /// <returns>The same application</returns>
    public static WebApplication UseApplication(this WebApplication app)
    {
        app.UseGlobalExceptionHandling();
        app.UseSwaggerDocumentation(DependencyInjection.SwaggerOptions.UiTitle);
        if (DependencyInjection.GetAllowedOrigins(app.Configuration).Length > 0)
            app.UseCorsPolicy(DependencyInjection.CorsPolicy);

        app.UseRateLimiter();
        app.UseAuthentication();
        if (app.Configuration.IsTenancyEnabled())
            app.UseTenantResolution();

        app.UseMiddleware<RequestContextMiddleware>();
        app.UseMiddleware<TokenVersionMiddleware>();
        app.UseAuthorization();
        app.MapEndpoints();

        return app;
    }

    /// <summary>
    /// Maps REST, gRPC and health endpoints
    /// </summary>
    /// <param name="app">Web application</param>
    private static void MapEndpoints(this WebApplication app)
    {
        app.MapCarter();
        app.MapDeadLetterEndpoints();
        app.MapGrpcService<AccountGrpcServiceImpl>();
        app.MapGrpcService<UserGrpcServiceImpl>();
        app.MapGrpcService<AccountProvisioningGrpcServiceImpl>();
        app.MapHealthChecks("/health");
    }
}
