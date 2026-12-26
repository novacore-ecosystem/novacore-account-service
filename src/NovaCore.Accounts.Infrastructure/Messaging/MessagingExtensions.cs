using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using MongoDB.Driver;

using NovaCore.Accounts.Application.Abstractions.Tenancy;
using NovaCore.Accounts.Infrastructure.Tenancy;
using NovaCore.BuildingBlock.Messaging.Abstractions;
using NovaCore.BuildingBlock.Messaging.Inbox;
using NovaCore.BuildingBlock.Messaging.Inbox.Configuration;
using NovaCore.BuildingBlock.Messaging.Kafka;
using NovaCore.BuildingBlock.Messaging.Kafka.Configuration;
using NovaCore.BuildingBlock.Messaging.Mongo;
using NovaCore.BuildingBlock.Messaging.Mongo.Configuration;
using NovaCore.BuildingBlock.Messaging.Outbox;
using NovaCore.BuildingBlock.Messaging.Outbox.Configuration;
using NovaCore.BuildingBlock.Persistence.Ef.AuditOutbox;

namespace NovaCore.Accounts.Infrastructure.Messaging;

internal static class MessagingExtensions
{
    private const string _outboxSection = "Outbox";

    /// <summary>
    /// Registers Kafka, the outbox that feeds it and the inbox that retries what it delivers
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <param name="serviceName">Service name</param>
    /// <returns>The same collection</returns>
    internal static IServiceCollection AddMessaging(
        this IServiceCollection services,
        IConfiguration configuration,
        string serviceName)
    {
        var kafka = configuration
            .GetSection("Kafka")
            .Get<KafkaOptions>() ?? new();
        var outbox = configuration
            .GetSection(_outboxSection)
            .Get<OutboxOptions>() ?? new();
        var mongo = configuration
            .GetSection(MongoSettings.Section)
            .Get<MongoSettings>() ?? new();
        var mongoConnectionString = configuration.GetConnectionString("MongoDB")
            ?? throw new InvalidOperationException("ConnectionStrings:MongoDB is not configured.");

        outbox.TopicPrefix = serviceName;
        var database = new MongoClient(mongoConnectionString).GetDatabase(mongo.Database);

        services
            .AddOptions<PermissionCatalogConsumerSettings>()
            .Bind(
                configuration.GetSection(
                    PermissionCatalogConsumerSettings.Section));
        services.AddSingleton<IIntegrationEventConsumer, PermissionCatalogChangedConsumer>();
        services
            .AddOptions<TenantInitializeConsumerSettings>()
            .Bind(configuration.GetSection(TenantInitializeConsumerSettings.Section));
        services.AddSingleton<IIntegrationEventConsumer, TenantInitializeRequestedConsumer>();
        services
            .AddOptions<TenantAppLinkedConsumerSettings>()
            .Bind(configuration.GetSection(TenantAppLinkedConsumerSettings.Section));
        services.AddSingleton<IIntegrationEventConsumer, TenantAppLinkedConsumer>();
        services.AddSingleton(database);
        services.AddSingleton<ITenantInitHistory, TenantInitHistory>();
        services.AddKafkaMessaging(serviceName, kafka);
        services.AddMongoOutbox(new MongoOutboxOptions
        {
            Database = database,
        });
        services.AddOutbox(outbox);
        services.AddAuditOutbox();
        services.AddMongoInbox(new MongoInboxOptions
        {
            Database = database,
        });
        services.AddInbox(ToInboxOptions(configuration));

        return services;
    }

    /// <summary>
    /// Builds inbox options whose retries double from two seconds up to five minutes
    /// </summary>
    /// <param name="configuration">Configuration</param>
    /// <returns>Options, overridden by the Inbox section</returns>
    private static InboxOptions ToInboxOptions(IConfiguration configuration)
    {
        var options = new InboxOptions
        {
            PollingInterval = TimeSpan.FromSeconds(2),
            MaxRetryCount = 7,
            InitialRetryDelay = TimeSpan.FromSeconds(1),
            MaximumRetryDelay = TimeSpan.FromMinutes(2),
        };
        configuration.GetSection("Inbox").Bind(options);

        return options;
    }
}
