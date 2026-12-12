namespace NovaCore.Accounts.Infrastructure.Verification;

public sealed class NotificationSettings
{
    /// <summary>Configuration section name.</summary>
    public const string Section = "Notifications";

    /// <summary>Whether codes are emailed by the notification service; off uses a fixed logged code.</summary>
    public bool Enabled { get; set; }
}
