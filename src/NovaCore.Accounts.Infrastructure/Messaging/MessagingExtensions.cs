using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using MongoDB.Driver;

using NovaCore.BuildingBlock.Messaging.Abstractions;
using NovaCore.BuildingBlock.Messaging.Kafka;
using NovaCore.BuildingBlock.Messaging.Kafka.Configuration;
using NovaCore.BuildingBlock.Messaging.Mongo;
using NovaCore.BuildingBlock.Messaging.Mongo.Configuration;
using NovaCore.BuildingBlock.Messaging.Outbox;
using NovaCore.BuildingBlock.Messaging.Outbox.Configuration;

namespace NovaCore.Accounts.Infrastructure.Messaging;

internal static class MessagingExtensions
{
    private const string _outboxSection = "Outbox";

    /// <summary>
    /// Registers Kafka and the Mongo-backed outbox that feeds it.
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
        var kafka = configuration.GetSection("Kafka").Get<KafkaOptions>() ?? new();
        var outbox = configuration.GetSection(_outboxSection).Get<OutboxOptions>() ?? new();
        var mongo = configuration.GetSection(MongoSettings.Section).Get<MongoSettings>() ?? new();

        if (string.IsNullOrWhiteSpace(mongo.ConnectionString))
            throw new InvalidOperationException($"{MongoSettings.Section}:ConnectionString is not configured.");

        outbox.TopicPrefix = serviceName;

        services.AddOptions<PermissionCatalogConsumerSettings>()
            .Bind(configuration.GetSection(PermissionCatalogConsumerSettings.Section));
        services.AddSingleton<IIntegrationEventConsumer, PermissionCatalogChangedConsumer>();
        services.AddKafkaMessaging(serviceName, kafka);
        services.AddMongoOutbox(new MongoOutboxOptions
        {
            Database = new MongoClient(mongo.ConnectionString).GetDatabase(mongo.Database)
        });
        services.AddOutbox(outbox);

        return services;
    }
}
