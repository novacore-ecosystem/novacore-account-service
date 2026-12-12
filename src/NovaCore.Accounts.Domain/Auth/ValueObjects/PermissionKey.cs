using System.Text.RegularExpressions;

namespace NovaCore.Accounts.Domain.Auth.ValueObjects;

/// <summary>
/// Key of a permission, e.g. "role:manage".
/// </summary>
public sealed partial class PermissionKey : StringValueObject
{
    /// <summary>Longest accepted value.</summary>
    public const int MaxLength = 200;

    private PermissionKey(string value) : base(value)
    {
    }

    /// <summary>
    /// Creates a normalized value.
    /// </summary>
    /// <param name="value">Raw value</param>
    /// <returns>The value object</returns>
    public static PermissionKey Create(string value)
    {
        Guard.NotEmpty(value, "Permission key");

        var normalized = value.Trim().ToLowerInvariant();

        if (normalized.Length > MaxLength)
            throw ExceptionFactory.ValueTooLarge($"Permission key cannot exceed {MaxLength} characters.");

        if (!Format().IsMatch(normalized))
            throw ExceptionFactory.InvalidFormat("Permission key must look like \"module:action\".");

        return new PermissionKey(normalized);
    }

    [GeneratedRegex(@"^[a-z][a-z0-9_\-]*(:[a-z0-9_\-*]+)+$")]
    private static partial Regex Format();
}
