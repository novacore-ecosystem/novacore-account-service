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
using NovaCore.Accounts.API;
using NovaCore.Accounts.Application;
using NovaCore.Accounts.Infrastructure;
using NovaCore.Accounts.Persistence;

using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Personal settings win over the shared files; environment variables and then Vault still win over them
builder.Configuration
    .AddJsonFile(
        "appsettings.secret.json",
        optional: true,
        reloadOnChange: false)
    .AddJsonFile(
        $"appsettings.{builder.Environment.EnvironmentName}.secret.json",
        optional: true,
        reloadOnChange: false)
    .AddEnvironmentVariables()
    .AddCommandLine(args);

// Local runs may keep the Vault address, token and paths in the personal secret file
(string Variable, string Setting)[] vaultSettings =
[
    ("VAULT_ADDR", "Vault:Address"),
    ("VAULT_TOKEN", "Vault:Token"),
    ("VAULT_PATHS", "Vault:Paths")
];
foreach (var (variable, setting) in vaultSettings)
{
    if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(variable)))
        Environment.SetEnvironmentVariable(variable, builder.Configuration[setting]);
}

await builder.Configuration.AddVaultSecretsAsync();

builder.Host.UseSerilog((context, config) => config
    .ConfigureAppLogging("accounts-api", context.Configuration.GetSection("Logging:App").Get<AppLoggingOptions>())
    .WriteToSeq(context.Configuration.GetSection("Logging:Seq").Get<SeqLoggingOptions>() ?? new() { Enabled = false }));

// REST and gRPC listen on separate ports because plaintext HTTP/2 cannot share one with HTTP/1.1
builder.WebHost.ConfigureKestrel(options =>
{
    var httpPort = int.Parse(builder.Configuration["ASPNETCORE_HTTP_PORT"] ?? "8080");
    options.ListenAnyIP(httpPort, listen => listen.Protocols = HttpProtocols.Http1);

    var grpcPort = int.Parse(builder.Configuration["ASPNETCORE_GRPC_PORT"] ?? "5002");
    options.ListenAnyIP(grpcPort, listen => listen.Protocols = HttpProtocols.Http2);
});

builder.Services
    .AddPersistence(builder.Configuration)
    .AddApplication()
    .AddInfrastructure(builder.Configuration)
    .AddPresentation(builder.Configuration)
    .AddOtlpTracing(
        "accounts-api",
        builder.Configuration.GetSection("Tracing").Get<TracingOptions>() ?? new() { Enabled = false },
        tracing => tracing
        .AddPersistenceTracing()
        .AddKafkaMessagingTracing()
        .AddInfrastructureTracing()
        .AddRedisCacheTracing());

var app = builder.Build();

// Migrations and seeding belong to the DbMigrator, which runs before this service starts
app.UseRedisTracing();
app.UseApplication();

app.Run();
