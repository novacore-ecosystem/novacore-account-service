namespace NovaCore.Accounts.Infrastructure.Messaging;

public sealed class MongoSettings
{
    /// <summary>Configuration section name.</summary>
    public const string Section = "Mongo";
    /// <summary>Database that holds the outbox collection.</summary>
    public string Database { get; set; } = "nova_core";
}
