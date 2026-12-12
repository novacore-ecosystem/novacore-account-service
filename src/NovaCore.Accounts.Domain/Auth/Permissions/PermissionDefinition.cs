using NovaCore.BuildingBlock.SharedKernel.Authorization;

namespace NovaCore.Accounts.Domain.Auth.Permissions;

/// <summary>
/// Permission that services declare and that can be granted.
/// </summary>
public sealed class PermissionDefinition : AggregateRoot<Guid>, IAuditable
{
    /// <summary>Key checked by endpoints.</summary>
    public PermissionKey Key { get; private set; } = null!;
    /// <summary>Group it is shown in.</summary>
    public Guid PermissionGroupId { get; private set; }
    /// <summary>Kinds of holders that may receive it.</summary>
    public PermissionProviderName AllowedProviders { get; private set; }
    /// <summary>Whether the platform owns it; it cannot be deleted.</summary>
    public bool IsSystemPermission { get; private set; }
    /// <summary>Lifecycle state.</summary>
    public PermissionDefinitionStatus Status { get; private set; }
    /// <summary>Texts per language.</summary>
    public ICollection<PermissionDefinitionTranslation> Translations { get; private set; } = [];

    private PermissionDefinition()
    {
    }

    /// <summary>
    /// Creates an active permission.
    /// </summary>
    /// <param name="key">Key checked by endpoints</param>
    /// <param name="permissionGroupId">Group id</param>
    /// <param name="allowedProviders">Kinds of holders that may receive it</param>
    /// <param name="isSystemPermission">Is owned by the platform</param>
    /// <returns>The permission</returns>
    public static PermissionDefinition Create(
        PermissionKey key,
        Guid permissionGroupId,
        PermissionProviderName allowedProviders,
        bool isSystemPermission = false)
    {
        Guard.NotEmpty(permissionGroupId, "Permission group id");

        return new PermissionDefinition
        {
            Id = Guid.CreateVersion7(),
            Key = key,
            PermissionGroupId = permissionGroupId,
            AllowedProviders = allowedProviders,
            IsSystemPermission = isSystemPermission,
            Status = PermissionDefinitionStatus.Active,
        };
    }

    /// <summary>
    /// Whether a kind of holder may receive the permission.
    /// </summary>
    /// <param name="provider">Kind of holder</param>
    /// <returns>True when allowed</returns>
    public bool Allows(PermissionProviderName provider) => AllowedProviders.HasFlag(provider);

    // ============================================================================
    // Structure
    // Fields a catalog update may change; texts are never overwritten by it.
    // ============================================================================
    #region Structure

    /// <summary>
    /// Moves the permission to another group.
    /// </summary>
    /// <param name="permissionGroupId">Group id</param>
    public void MoveToGroup(Guid permissionGroupId)
    {
        Guard.NotEmpty(permissionGroupId, "Permission group id");

        PermissionGroupId = permissionGroupId;
    }

    /// <summary>
    /// Replaces the kinds of holders that may receive it.
    /// </summary>
    /// <param name="allowedProviders">Kinds of holders</param>
    public void AllowProviders(PermissionProviderName allowedProviders) => AllowedProviders = allowedProviders;

    #endregion

    // ============================================================================
    // Lifecycle
    // Active permissions are granted; the other states keep or stop existing grants.
    // ============================================================================
    #region Lifecycle

    /// <summary>
    /// Makes the permission usable.
    /// </summary>
    public void Activate() => Status = PermissionDefinitionStatus.Active;

    /// <summary>
    /// Keeps existing grants but discourages new ones.
    /// </summary>
    public void Deprecate() => Status = PermissionDefinitionStatus.Deprecated;

    /// <summary>
    /// Stops the permission from being granted.
    /// </summary>
    public void Disable() => Status = PermissionDefinitionStatus.Disabled;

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
            Translations.Add(PermissionDefinitionTranslation.Create(Id, languageCode, displayName, description));
        else
            translation.UpdateContent(displayName, description);
    }

    #endregion
}
