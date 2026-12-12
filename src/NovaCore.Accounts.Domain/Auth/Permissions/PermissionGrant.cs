using NovaCore.BuildingBlock.SharedKernel.Authorization;

namespace NovaCore.Accounts.Domain.Auth.Permissions;

/// <summary>
/// Permission given to one holder, such as a role.
/// </summary>
public sealed class PermissionGrant : BaseEntity<Guid>, IAuditable
{
    /// <summary>Granted permission.</summary>
    public Guid PermissionDefinitionId { get; private set; }
    /// <summary>Kind of holder.</summary>
    public PermissionProviderName ProviderName { get; private set; }
    /// <summary>Id of the holder, as text so non-id holders fit.</summary>
    public string ProviderKey { get; private set; } = string.Empty;

    private PermissionGrant()
    {
    }

    /// <summary>
    /// Grants a permission after checking the holder kind is allowed.
    /// </summary>
    /// <param name="definition">Permission to grant</param>
    /// <param name="providerName">Kind of holder</param>
    /// <param name="providerKey">Id of the holder</param>
    /// <returns>The grant</returns>
    public static PermissionGrant Create(
        PermissionDefinition definition,
        PermissionProviderName providerName,
        string providerKey)
    {
        if (!providerName.IsSingleValue())
            throw ExceptionFactory.InvalidRange($"Provider must be exactly one kind of holder, got \"{providerName}\".");

        Guard.NotEmpty(providerKey, "Provider key");

        if (!definition.Allows(providerName))
            throw ExceptionFactory.InvalidState($"Permission \"{definition.Key}\" cannot be granted to {providerName.ToName()}.");

        return new PermissionGrant
        {
            Id = Guid.CreateVersion7(),
            PermissionDefinitionId = definition.Id,
            ProviderName = providerName,
            ProviderKey = providerKey,
        };
    }
}
