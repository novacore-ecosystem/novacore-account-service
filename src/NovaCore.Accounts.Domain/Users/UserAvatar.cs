namespace NovaCore.Accounts.Domain.Users;

/// <summary>
/// Picture of a user, stored as media elsewhere.
/// </summary>
public sealed class UserAvatar : BaseEntity, IAuditable
{
    /// <summary>User the avatar belongs to.</summary>
    public Guid UserId { get; private set; }
    /// <summary>Media of the picture.</summary>
    public Guid MediaId { get; private set; }
    /// <summary>Media of the small version.</summary>
    public Guid? ThumbnailMediaId { get; private set; }
    /// <summary>How the picture is fitted.</summary>
    public AvatarDisplayMode DisplayMode { get; private set; }
    /// <summary>Counts replacements, to bust caches.</summary>
    public int Version { get; private set; }

    private UserAvatar()
    {
    }

    /// <summary>
    /// Creates an avatar.
    /// </summary>
    /// <param name="userId">User id</param>
    /// <param name="mediaId">Media of the picture</param>
    /// <param name="thumbnailMediaId">Media of the small version</param>
    /// <param name="displayMode">How the picture is fitted</param>
    /// <param name="version">Replacement counter</param>
    /// <returns>The avatar</returns>
    internal static UserAvatar Create(
        Guid userId,
        Guid mediaId,
        Guid? thumbnailMediaId,
        AvatarDisplayMode displayMode,
        int version)
    {
        Guard.NotEmpty(mediaId, "Avatar media id");

        return new UserAvatar
        {
            UserId = userId,
            MediaId = mediaId,
            ThumbnailMediaId = thumbnailMediaId,
            DisplayMode = displayMode,
            Version = version,
        };
    }
}
