namespace NovaCore.Accounts.Domain.Auth.Permissions;

/// <summary>
/// Set of related permissions shown together.
/// </summary>
public sealed class PermissionGroup : AggregateRoot<Guid>, IAuditable
{
    /// <summary>Stable identifier.</summary>
    public PermissionGroupCode Code { get; private set; } = null!;
    /// <summary>Position among groups.</summary>
    public int SortOrder { get; private set; }
    /// <summary>Texts per language.</summary>
    public ICollection<PermissionGroupTranslation> Translations { get; private set; } = [];

    private PermissionGroup()
    {
    }

    /// <summary>
    /// Creates a group.
    /// </summary>
    /// <param name="code">Stable identifier</param>
    /// <param name="sortOrder">Position among groups</param>
    /// <returns>The group</returns>
    public static PermissionGroup Create(
        PermissionGroupCode code,
        int sortOrder = 0)
        => new()
        {
            Id = Guid.CreateVersion7(),
            Code = code,
            SortOrder = sortOrder,
        };

    /// <summary>
    /// Moves the group among its siblings.
    /// </summary>
    /// <param name="sortOrder">Position among groups</param>
    public void Reorder(int sortOrder) => SortOrder = sortOrder;

    /// <summary>
    /// Adds or replaces the text of a language.
    /// </summary>
    /// <param name="languageCode">Language</param>
    /// <param name="displayName">Name shown to users</param>
    /// <param name="description">Longer explanation</param>
    public void Translate(
        LanguageCode languageCode,
        string displayName,
        string? description = null)
    {
        var translation = Translations.FirstOrDefault(x => x.LanguageCode == languageCode);

        if (translation is null)
            Translations.Add(PermissionGroupTranslation.Create(Id, languageCode, displayName, description));
        else
            translation.UpdateContent(displayName, description);
    }
}
