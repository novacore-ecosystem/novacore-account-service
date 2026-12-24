using System.Text.RegularExpressions;

namespace NovaCore.Accounts.Domain.Auth.ValueObjects;

/// <summary>
/// Key of a permission as service, resource and action, e.g. "account-service:roles:manage"
/// </summary>
public sealed partial class PermissionKey : StringValueObject
{
    /// <summary>Longest accepted value</summary>
    public const int MaxLength = 200;

    private PermissionKey(string value) : base(value)
    {
    }

    /// <summary>
    /// Creates a normalized value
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
            throw ExceptionFactory.InvalidFormat("Permission key must look like \"service:resource:action\".");

        return new PermissionKey(normalized);
    }

    [GeneratedRegex(@"^(system:root|[a-z][a-z0-9]*(-[a-z0-9]+)*:full|[a-z][a-z0-9]*(-[a-z0-9]+)*(:[a-z][a-z0-9]*(-[a-z0-9]+)*){2,})$")]
    private static partial Regex Format();
}
