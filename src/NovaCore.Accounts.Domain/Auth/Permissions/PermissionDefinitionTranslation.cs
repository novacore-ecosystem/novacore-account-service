namespace NovaCore.Accounts.Domain.Auth.Permissions;

/// <summary>
/// Display text of a permission in one language.
/// </summary>
public sealed class PermissionDefinitionTranslation : TranslationBase
{
    private PermissionDefinitionTranslation()
    {
    }

    private PermissionDefinitionTranslation(
        Guid ownerId,
        LanguageCode languageCode,
        string displayName,
        string? description) : base(ownerId, languageCode, displayName, description)
    {
    }

    /// <summary>
    /// Creates a translation.
    /// </summary>
    /// <param name="permissionDefinitionId">Id of the translated permissionDefinition</param>
    /// <param name="languageCode">Language</param>
    /// <param name="displayName">Name shown to users</param>
    /// <param name="description">Longer explanation</param>
    /// <returns>The translation</returns>
    internal static PermissionDefinitionTranslation Create(
        Guid permissionDefinitionId,
        LanguageCode languageCode,
        string displayName,
        string? description)
        => new(permissionDefinitionId, languageCode, displayName, description);
}
