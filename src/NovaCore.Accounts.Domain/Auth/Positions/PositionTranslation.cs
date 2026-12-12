namespace NovaCore.Accounts.Domain.Auth.Positions;

/// <summary>
/// Display text of a position in one language.
/// </summary>
public sealed class PositionTranslation : TranslationBase
{
    private PositionTranslation()
    {
    }

    private PositionTranslation(
        Guid ownerId,
        LanguageCode languageCode,
        string displayName,
        string? description) : base(ownerId, languageCode, displayName, description)
    {
    }

    /// <summary>
    /// Creates a translation.
    /// </summary>
    /// <param name="positionId">Id of the translated position</param>
    /// <param name="languageCode">Language</param>
    /// <param name="displayName">Name shown to users</param>
    /// <param name="description">Longer explanation</param>
    /// <returns>The translation</returns>
    internal static PositionTranslation Create(
        Guid positionId,
        LanguageCode languageCode,
        string displayName,
        string? description)
        => new(positionId, languageCode, displayName, description);
}
