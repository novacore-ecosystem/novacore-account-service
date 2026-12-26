namespace NovaCore.Accounts.Infrastructure.Messaging;

public sealed class TenantAppLinkedConsumerSettings
{
    public const string Section = "TenantAppLinkedConsumer";

    /// <summary>Topics that carry app grants of tenants; empty disables the consumer</summary>
    public string[] Topics { get; set; } = [];
}
