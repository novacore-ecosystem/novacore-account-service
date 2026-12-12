namespace NovaCore.Accounts.Domain.Auth.Roles;

/// <summary>
/// Named bundle of permissions.
/// </summary>
public sealed class Role : AggregateRoot<Guid>, IAuditable
{
    /// <summary>Name.</summary>
    public string Name { get; private set; } = string.Empty;
    /// <summary>Stable identifier.</summary>
    public RoleCode Code { get; private set; } = null!;
    /// <summary>Explanation.</summary>
    public string? Description { get; private set; }
    /// <summary>Whether the platform owns it; it cannot be renamed or deleted.</summary>
    public bool IsSystemRole { get; private set; }
    /// <summary>Texts per language.</summary>
    public ICollection<RoleTranslation> Translations { get; private set; } = [];

    private Role()
    {
    }

    /// <summary>
    /// Creates a role.
    /// </summary>
    /// <param name="name">Name</param>
    /// <param name="code">Stable identifier</param>
    /// <param name="description">Explanation</param>
    /// <param name="isSystemRole">Is owned by the platform</param>
    /// <returns>The role</returns>
    public static Role Create(
        string name,
        RoleCode code,
        string? description = null,
        bool isSystemRole = false)
    {
        Guard.NotEmpty(name, "Role name");

        return new Role
        {
            Id = Guid.CreateVersion7(),
            Name = name,
            Code = code,
            Description = description,
            IsSystemRole = isSystemRole,
        };
    }

    // ============================================================================
    // Details
    // Name and explanation; system roles keep their name.
    // ============================================================================
    #region Details

    /// <summary>
    /// Renames the role.
    /// </summary>
    /// <param name="name">Name</param>
    public void Rename(string name)
    {
        if (IsSystemRole)
            throw ExceptionFactory.InvalidState("Cannot rename a system role.");

        Guard.NotEmpty(name, "Role name");

        Name = name;
    }

    /// <summary>
    /// Replaces the explanation.
    /// </summary>
    /// <param name="description">Explanation</param>
    public void UpdateDescription(string? description) => Description = description;

    #endregion

    // ============================================================================
    // Translations
    // Texts per language.
    // ============================================================================
    #region Translations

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
            Translations.Add(RoleTranslation.Create(Id, languageCode, displayName, description));
        else
            translation.UpdateContent(displayName, description);
    }

    #endregion
}
