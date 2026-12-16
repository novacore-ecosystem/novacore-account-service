namespace NovaCore.Accounts.Domain.Users;

/// <summary>
/// Which notifications a user wants, by channel and topic
/// </summary>
public sealed class UserNotificationSetting : BaseEntity, IAuditable
{
    /// <summary>User the settings belong to</summary>
    public Guid UserId { get; private set; }
    /// <summary>Email channel</summary>
    public bool EmailEnabled { get; private set; } = true;
    /// <summary>SMS channel</summary>
    public bool SmsEnabled { get; private set; }
    /// <summary>Push channel</summary>
    public bool PushEnabled { get; private set; } = true;
    /// <summary>In-app realtime channel</summary>
    public bool RealtimeEnabled { get; private set; } = true;
    /// <summary>Marketing topic</summary>
    public bool MarketingEnabled { get; private set; }
    /// <summary>Order topic</summary>
    public bool OrderEnabled { get; private set; } = true;
    /// <summary>Promotion topic</summary>
    public bool PromotionEnabled { get; private set; }
    /// <summary>Security topic</summary>
    public bool SecurityEnabled { get; private set; } = true;

    private UserNotificationSetting()
    {
    }

    /// <summary>
    /// Creates settings with defaults
    /// </summary>
    /// <param name="userId">User id</param>
    /// <returns>The settings</returns>
    internal static UserNotificationSetting Create(
        Guid userId) => new()
        {
            UserId = userId,
        };

    /// <summary>
    /// Replaces every choice
    /// </summary>
    /// <param name="emailEnabled">Email channel</param>
    /// <param name="smsEnabled">SMS channel</param>
    /// <param name="pushEnabled">Push channel</param>
    /// <param name="realtimeEnabled">In-app realtime channel</param>
    /// <param name="marketingEnabled">Marketing topic</param>
    /// <param name="orderEnabled">Order topic</param>
    /// <param name="promotionEnabled">Promotion topic</param>
    /// <param name="securityEnabled">Security topic</param>
    internal void Update(
        bool emailEnabled,
        bool smsEnabled,
        bool pushEnabled,
        bool realtimeEnabled,
        bool marketingEnabled,
        bool orderEnabled,
        bool promotionEnabled,
        bool securityEnabled)
    {
        EmailEnabled = emailEnabled;
        SmsEnabled = smsEnabled;
        PushEnabled = pushEnabled;
        RealtimeEnabled = realtimeEnabled;
        MarketingEnabled = marketingEnabled;
        OrderEnabled = orderEnabled;
        PromotionEnabled = promotionEnabled;
        SecurityEnabled = securityEnabled;
    }
}
