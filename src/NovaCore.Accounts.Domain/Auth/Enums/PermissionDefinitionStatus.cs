namespace NovaCore.Accounts.Domain.Auth.Enums;

/// <summary>
/// Lifecycle state of a permission.
/// </summary>
public enum PermissionDefinitionStatus : byte
{
    /// <summary>In use.</summary>
    Active = 0,
    /// <summary>Still granted, not for new use.</summary>
    Deprecated = 1,
    /// <summary>Not granted.</summary>
    Disabled = 2,
}
