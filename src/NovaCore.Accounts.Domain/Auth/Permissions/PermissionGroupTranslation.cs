namespace NovaCore.Accounts.Domain.Auth.Permissions;

/// <summary>
/// Display text of a permission group in one language.
/// </summary>
public sealed class PermissionGroupTranslation : TranslationBase
{
    private PermissionGroupTranslation()
    {
    }

    private PermissionGroupTranslation(
        Guid ownerId,
        LanguageCode languageCode,
        string displayName,
        string? description) : base(ownerId, languageCode, displayName, description)
    {
    }

    /// <summary>
    /// Creates a translation.
    /// </summary>
    /// <param name="permissionGroupId">Id of the translated permissionGroup</param>
    /// <param name="languageCode">Language</param>
    /// <param name="displayName">Name shown to users</param>
    /// <param name="description">Longer explanation</param>
    /// <returns>The translation</returns>
    internal static PermissionGroupTranslation Create(
        Guid permissionGroupId,
        LanguageCode languageCode,
        string displayName,
        string? description)
        => new(permissionGroupId, languageCode, displayName, description);
}
