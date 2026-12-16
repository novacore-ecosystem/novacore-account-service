namespace NovaCore.Accounts.Domain.Auth.ValueObjects;

/// <summary>
/// Unique code of a role
/// </summary>
public sealed class RoleCode : SnakeCaseCode
{
    private RoleCode(string value) : base(value)
    {
    }

    /// <summary>
    /// Creates a normalized value
    /// </summary>
    /// <param name="value">Raw value</param>
    /// <returns>The value object</returns>
    public static RoleCode Create(
        string value) => new(Validate(value, "Role code"));
}
