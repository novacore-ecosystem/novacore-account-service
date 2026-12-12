namespace NovaCore.Accounts.Infrastructure.Messaging;

public sealed class MongoSettings
{
    /// <summary>Configuration section name.</summary>
    public const string Section = "Mongo";

    /// <summary>Connection string of the shared Mongo that stores the outbox.</summary>
    public string ConnectionString { get; set; } = string.Empty;
    /// <summary>Database that holds the outbox collection.</summary>
    public string Database { get; set; } = "nova_core";
}
