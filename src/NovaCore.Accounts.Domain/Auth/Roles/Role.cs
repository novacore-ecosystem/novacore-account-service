namespace NovaCore.Accounts.Domain.Auth.Roles;

/// <summary>
/// Named bundle of permissions
/// </summary>
public sealed class Role : AggregateRoot<Guid>, IAuditable
{
    /// <summary>Name</summary>
    public string Name { get; private set; } = string.Empty;
    /// <summary>Stable identifier</summary>
    public RoleCode Code { get; private set; } = null!;
    /// <summary>Explanation</summary>
    public string? Description { get; private set; }
    /// <summary>App the role belongs to; null for a role of the platform itself</summary>
    public Guid? AppId { get; private set; }
    /// <summary>Whether it is fixed by the platform; only root can delete it or switch this flag, others may still rename and translate it</summary>
    public bool IsStatic { get; private set; }
    /// <summary>Whether other tenants can see and use it</summary>
    public bool IsPublic { get; private set; }
    /// <summary>Whether new accounts receive it on registration</summary>
    public bool IsDefault { get; private set; }
    /// <summary>Texts per language</summary>
    public ICollection<RoleTranslation> Translations { get; private set; } = [];

    private Role()
    {
    }

    /// <summary>
    /// Creates a role
    /// </summary>
    /// <param name="name">Name</param>
    /// <param name="code">Stable identifier</param>
    /// <param name="description">Explanation</param>
    /// <param name="isStatic">Is fixed by the platform</param>
    /// <param name="isPublic">Is usable by other tenants</param>
    /// <param name="isDefault">Is given to new accounts</param>
    /// <param name="appId">App the role belongs to</param>
    /// <returns>The role</returns>
    public static Role Create(
        string name,
        RoleCode code,
        string? description = null,
        bool isStatic = false,
        bool isPublic = false,
        bool isDefault = false,
        Guid? appId = null)
    {
        Guard.NotEmpty(name, "Role name");

        return new Role
        {
            Id = Guid.CreateVersion7(),
            Name = name,
            Code = code,
            Description = description,
            IsStatic = isStatic,
            IsPublic = isPublic,
            IsDefault = isDefault,
            AppId = appId,
        };
    }

    // ============================================================================
    // Details
    // Name and explanation.
    // ============================================================================
    #region Details

    /// <summary>
    /// Renames the role
    /// </summary>
    /// <param name="name">Name</param>
    public void Rename(string name)
    {
        Guard.NotEmpty(name, "Role name");

        Name = name;
    }

    /// <summary>
    /// Replaces the explanation
    /// </summary>
    /// <param name="description">Explanation</param>
    public void UpdateDescription(
        string? description) => Description = description;

    #endregion

    // ============================================================================
    // Flags
    // Switches that change how the role is protected and used.
    // ============================================================================
    #region Flags

    /// <summary>
    /// Marks the role as given to new accounts or not
    /// </summary>
    /// <param name="isDefault">Is given to new accounts</param>
    public void SetDefault(bool isDefault) => IsDefault = isDefault;

    /// <summary>
    /// Marks the role as fixed by the platform or not
    /// </summary>
    /// <param name="isStatic">Is fixed by the platform</param>
    public void SetStatic(bool isStatic) => IsStatic = isStatic;

    #endregion

    // ============================================================================
    // Translations
    // Texts per language.
    // ============================================================================
    #region Translations

    /// <summary>
    /// Adds or replaces the text of a language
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
            Translations.Add(RoleTranslation.Create(
                Id,
                languageCode,
                displayName,
                description));
        else
            translation.UpdateContent(displayName, description);
    }

    #endregion
}
