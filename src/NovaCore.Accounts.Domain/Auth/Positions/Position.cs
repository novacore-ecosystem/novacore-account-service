namespace NovaCore.Accounts.Domain.Auth.Positions;

/// <summary>
/// Job title that carries a set of roles.
/// </summary>
public sealed class Position : AggregateRoot<Guid>, IAuditable
{
    /// <summary>Stable identifier.</summary>
    public PositionCode Code { get; private set; } = null!;
    /// <summary>Name.</summary>
    public string Name { get; private set; } = string.Empty;
    /// <summary>Explanation.</summary>
    public string? Description { get; private set; }
    /// <summary>Whether the platform owns it; it cannot be renamed or deleted.</summary>
    public bool IsSystemPosition { get; private set; }
    /// <summary>Roles the position carries.</summary>
    public ICollection<PositionRole> Roles { get; private set; } = [];
    /// <summary>Texts per language.</summary>
    public ICollection<PositionTranslation> Translations { get; private set; } = [];

    private Position()
    {
    }

    /// <summary>
    /// Creates a position.
    /// </summary>
    /// <param name="name">Name</param>
    /// <param name="code">Stable identifier</param>
    /// <param name="description">Explanation</param>
    /// <param name="isSystemPosition">Is owned by the platform</param>
    /// <returns>The position</returns>
    public static Position Create(
        string name,
        PositionCode code,
        string? description = null,
        bool isSystemPosition = false)
    {
        Guard.NotEmpty(name, "Position name");

        return new Position
        {
            Id = Guid.CreateVersion7(),
            Code = code,
            Name = name,
            Description = description,
            IsSystemPosition = isSystemPosition,
        };
    }

    // ============================================================================
    // Details
    // Name and explanation; system positions keep their name.
    // ============================================================================
    #region Details

    /// <summary>
    /// Renames the position.
    /// </summary>
    /// <param name="name">Name</param>
    public void Rename(string name)
    {
        if (IsSystemPosition)
            throw ExceptionFactory.InvalidState("Cannot rename a system position.");

        Guard.NotEmpty(name, "Position name");

        Name = name;
    }

    /// <summary>
    /// Replaces the explanation.
    /// </summary>
    /// <param name="description">Explanation</param>
    public void UpdateDescription(string? description) => Description = description;

    #endregion

    // ============================================================================
    // Roles
    // Roles every holder of the position receives.
    // ============================================================================
    #region Roles

    /// <summary>
    /// Adds a role; adding one already present changes nothing.
    /// </summary>
    /// <param name="roleId">Role id</param>
    public void AssignRole(Guid roleId)
    {
        if (Roles.Any(x => x.RoleId == roleId)) return;

        Roles.Add(PositionRole.Create(Id, roleId));
    }

    /// <summary>
    /// Removes a role.
    /// </summary>
    /// <param name="roleId">Role id</param>
    public void RemoveRole(Guid roleId)
    {
        var role = Roles.FirstOrDefault(x => x.RoleId == roleId);
        if (role is null) return;

        Roles.Remove(role);
    }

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
            Translations.Add(PositionTranslation.Create(Id, languageCode, displayName, description));
        else
            translation.UpdateContent(displayName, description);
    }

    #endregion
}
