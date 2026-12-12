namespace NovaCore.Accounts.Domain.Common;

/// <summary>
/// Display text of an owner in one language; shares the owner's id.
/// </summary>
public abstract class TranslationBase : BaseEntity<Guid>, IAuditable
{
    /// <summary>Language of the text.</summary>
    public LanguageCode LanguageCode { get; private set; } = null!;
    /// <summary>Name shown to users.</summary>
    public string DisplayName { get; private set; } = string.Empty;
    /// <summary>Longer explanation.</summary>
    public string? Description { get; private set; }

    /// <summary>
    /// Restores a translation.
    /// </summary>
    protected TranslationBase()
    {
    }

    /// <summary>
    /// Creates a translation.
    /// </summary>
    /// <param name="ownerId">Id of the translated owner</param>
    /// <param name="languageCode">Language</param>
    /// <param name="displayName">Name shown to users</param>
    /// <param name="description">Longer explanation</param>
    protected TranslationBase(
        Guid ownerId,
        LanguageCode languageCode,
        string displayName,
        string? description)
    {
        Guard.NotEmpty(displayName, "Translated display name");

        Id = ownerId;
        LanguageCode = languageCode;
        DisplayName = displayName;
        Description = description;
    }

    /// <summary>
    /// Replaces the text.
    /// </summary>
    /// <param name="displayName">Name shown to users</param>
    /// <param name="description">Longer explanation</param>
    public void UpdateContent(
        string displayName,
        string? description)
    {
        Guard.NotEmpty(displayName, "Translated display name");

        DisplayName = displayName;
        Description = description;
    }
}
