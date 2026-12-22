namespace NovaCore.Accounts.Infrastructure.Messaging;

public sealed class TenantInitializeConsumerSettings
{
    public const string Section = "TenantInitializeConsumer";

    /// <summary>Topics that carry tenant initialization requests; empty disables the consumer</summary>
    public string[] Topics { get; set; } = [];
}
