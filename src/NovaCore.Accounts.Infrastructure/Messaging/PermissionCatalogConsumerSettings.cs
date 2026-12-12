namespace NovaCore.Accounts.Infrastructure.Messaging;

public sealed class PermissionCatalogConsumerSettings
{
    public const string Section = "PermissionCatalogConsumer";

    /// <summary>Topics that carry permission catalog changes; empty disables the consumer.</summary>
    public string[] Topics { get; set; } = [];
}
