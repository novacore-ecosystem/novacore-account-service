namespace NovaCore.Accounts.Domain.Users;

/// <summary>
/// What a user shares and allows to be tracked
/// </summary>
public sealed class UserPrivacySetting : BaseEntity, IAuditable
{
    /// <summary>User the settings belong to</summary>
    public Guid UserId { get; private set; }
    /// <summary>Show the birthday to others</summary>
    public bool ShowBirthday { get; private set; }
    /// <summary>Show the email to others</summary>
    public bool ShowEmail { get; private set; }
    /// <summary>Show the phone number to others</summary>
    public bool ShowPhoneNumber { get; private set; }
    /// <summary>Allow activity tracking</summary>
    public bool AllowTracking { get; private set; }
    /// <summary>Allow recommendations</summary>
    public bool AllowRecommendation { get; private set; }
    /// <summary>Allow personalized ads</summary>
    public bool AllowPersonalizedAds { get; private set; }

    private UserPrivacySetting()
    {
    }

    /// <summary>
    /// Creates settings with everything private
    /// </summary>
    /// <param name="userId">User id</param>
    /// <returns>The settings</returns>
    internal static UserPrivacySetting Create(
        Guid userId) => new()
        {
            UserId = userId,
        };

    /// <summary>
    /// Replaces every choice
    /// </summary>
    /// <param name="showBirthday">Show the birthday</param>
    /// <param name="showEmail">Show the email</param>
    /// <param name="showPhoneNumber">Show the phone number</param>
    /// <param name="allowTracking">Allow activity tracking</param>
    /// <param name="allowRecommendation">Allow recommendations</param>
    /// <param name="allowPersonalizedAds">Allow personalized ads</param>
    internal void Update(
        bool showBirthday,
        bool showEmail,
        bool showPhoneNumber,
        bool allowTracking,
        bool allowRecommendation,
        bool allowPersonalizedAds)
    {
        ShowBirthday = showBirthday;
        ShowEmail = showEmail;
        ShowPhoneNumber = showPhoneNumber;
        AllowTracking = allowTracking;
        AllowRecommendation = allowRecommendation;
        AllowPersonalizedAds = allowPersonalizedAds;
    }
}
