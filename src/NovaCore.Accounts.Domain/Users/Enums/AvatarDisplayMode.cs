namespace NovaCore.Accounts.Domain.Users.Enums;

/// <summary>
/// How an avatar is fitted into its frame.
/// </summary>
public enum AvatarDisplayMode : byte
{
    /// <summary>Unchanged.</summary>
    Original = 1,
    /// <summary>Cropped to fill.</summary>
    Crop = 2,
    /// <summary>Stretched to fill.</summary>
    Fill = 3,
    /// <summary>Scaled to fit.</summary>
    Fit = 4,
}
