namespace NovaCore.Accounts.Domain.Auth.Roles;

/// <summary>
/// Display text of a role in one language
/// </summary>
public sealed class RoleTranslation : TranslationBase
{
    private RoleTranslation()
    {
    }

    private RoleTranslation(
        Guid ownerId,
        LanguageCode languageCode,
        string displayName,
        string? description) : base(
            ownerId,
            languageCode,
            displayName,
            description)
    {
    }

    /// <summary>
    /// Creates a translation
    /// </summary>
    /// <param name="roleId">Id of the translated role</param>
    /// <param name="languageCode">Language</param>
    /// <param name="displayName">Name shown to users</param>
    /// <param name="description">Longer explanation</param>
    /// <returns>The translation</returns>
    internal static RoleTranslation Create(
        Guid roleId,
        LanguageCode languageCode,
        string displayName,
        string? description)
        => new(
            roleId,
            languageCode,
            displayName,
            description);
}
