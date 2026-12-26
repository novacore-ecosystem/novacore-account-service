using Microsoft.AspNetCore.Server.Kestrel.Core;

using NovaCore.BuildingBlock.Caching.Redis.Tracing;
using NovaCore.BuildingBlock.Infrastructure.Observability;
using NovaCore.BuildingBlock.Messaging.Kafka.Tracing;
using NovaCore.BuildingBlock.Observability.Logging;
using NovaCore.BuildingBlock.Observability.Logging.Configuration;
using NovaCore.BuildingBlock.Observability.Logging.Seq;
using NovaCore.BuildingBlock.Observability.Logging.Seq.Configuration;
using NovaCore.BuildingBlock.Observability.Tracing;
using NovaCore.BuildingBlock.Observability.Tracing.Configuration;
using NovaCore.BuildingBlock.Vault;
using NovaCore.BuildingBlock.Vault.Configuration;
using NovaCore.Accounts.API;
using NovaCore.Accounts.Application;
using NovaCore.Accounts.Infrastructure;
using NovaCore.Accounts.Infrastructure.Tenancy;
using NovaCore.Accounts.Persistence;

using Serilog;
using Serilog.Events;

var builder = WebApplication.CreateBuilder(args);

// Personal secret files are added after environment variables and the command line, so they always win; only Vault is read later
builder.Configuration
    .AddJsonFile(
        "appsettings.secret.json",
        optional: true,
        reloadOnChange: false)
    .AddJsonFile(
        $"appsettings.{builder.Environment.EnvironmentName}.secret.json",
        optional: true,
        reloadOnChange: false);

var vault = builder.Configuration
    .GetSection("Vault")
    .Get<VaultOptions>() ?? new();
await builder.Configuration.AddVaultSecretsAsync(vault);

builder.Host.UseSerilog((context, config) => config
    .ConfigureAppLogging(
        "accounts-api",
        context.Configuration
            .GetSection("Logging:App")
            .Get<AppLoggingOptions>())
    // Request pipeline, EF commands and HTTP client chatter drown out the service logs
    .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.EntityFrameworkCore", LogEventLevel.Warning)
    .MinimumLevel.Override("System.Net.Http", LogEventLevel.Warning)
    .WriteToSeq(
        context.Configuration
            .GetSection("Logging:Seq")
            .Get<SeqLoggingOptions>() ?? new()
            {
                Enabled = false,
            }));

// REST and gRPC listen on separate ports because plaintext HTTP/2 cannot share one with HTTP/1.1
builder.WebHost.ConfigureKestrel(options =>
{
    var httpPort = int.Parse(
        builder.Configuration["ASPNETCORE_HTTP_PORT"] ?? "8080");
    options.ListenAnyIP(
        httpPort,
        listen => listen.Protocols = HttpProtocols.Http1);

    var grpcPort = int.Parse(
        builder.Configuration["ASPNETCORE_GRPC_PORT"] ?? "5002");
    options.ListenAnyIP(
        grpcPort,
        listen => listen.Protocols = HttpProtocols.Http2);
});

builder.Services
    .AddTenancy(builder.Configuration)
    .AddPersistence(builder.Configuration)
    .AddApplication()
    .AddInfrastructure(builder.Configuration)
    .AddPresentation(builder.Configuration)
    .AddOtlpTracing(
        "accounts-api",
        builder.Configuration
            .GetSection("Tracing")
            .Get<TracingOptions>() ?? new()
            {
                Enabled = false,
            },
        tracing => tracing
        .AddPersistenceTracing()
        .AddKafkaMessagingTracing()
        .AddInfrastructureTracing()
        .AddRedisCacheTracing());

var app = builder.Build();

// Migrations and seeding run separately, before this service starts
app.UseRedisTracing();
app.UseApplication();

app.Run();
