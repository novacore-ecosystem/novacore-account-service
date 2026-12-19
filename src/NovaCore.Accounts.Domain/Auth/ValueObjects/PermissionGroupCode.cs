namespace NovaCore.Accounts.Domain.Auth.ValueObjects;

/// <summary>
/// Unique code of a permission group
/// </summary>
public sealed class PermissionGroupCode : SnakeCaseCode
{
    private PermissionGroupCode(string value) : base(value)
    {
    }

    /// <summary>
    /// Creates a normalized value
    /// </summary>
    /// <param name="value">Raw value</param>
    /// <returns>The value object</returns>
    public static PermissionGroupCode Create(
        string value) => new(Validate(value, "Permission group code"));
}
