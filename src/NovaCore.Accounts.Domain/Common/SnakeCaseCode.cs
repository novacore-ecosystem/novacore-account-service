using System.Text.RegularExpressions;

namespace NovaCore.Accounts.Domain.Common;

/// <summary>
/// Base of lowercase snake_case identifiers
/// </summary>
public abstract partial class SnakeCaseCode(
    string value) : StringValueObject(value)
{
    /// <summary>Longest accepted value</summary>
    public const int MaxLength = 100;

    /// <summary>
    /// Whether the value is acceptable
    /// </summary>
    /// <param name="value">Raw value</param>
    /// <returns>True when valid</returns>
    public static bool IsValid(
        string? value) => FindError(value, "Code") is null;

    /// <summary>
    /// Validates and normalizes a raw value
    /// </summary>
    /// <param name="value">Raw value</param>
    /// <param name="label">Name used in errors</param>
    /// <returns>Trimmed lowercase value</returns>
    protected static string Validate(
        string? value,
        string label)
    {
        var error = FindError(value, label);
        if (error is not null) throw error;

        return value!.Trim().ToLowerInvariant();
    }

    /// <summary>
    /// Finds why a value is not acceptable
    /// </summary>
    /// <param name="value">Raw value</param>
    /// <param name="label">Name used in errors</param>
    /// <returns>The error, or null when valid</returns>
    private static InvalidArgumentException? FindError(
        string? value,
        string label)
    {
        if (string.IsNullOrWhiteSpace(value))
            return ExceptionFactory.RequiredField($"{label} cannot be empty.");

        var normalized = value.Trim().ToLowerInvariant();
        if (normalized.Length > MaxLength)
            return ExceptionFactory.ValueTooLarge($"{label} cannot exceed {MaxLength} characters.");

        if (!Format().IsMatch(normalized))
            return ExceptionFactory.InvalidFormat($"{label} must be lowercase snake_case, e.g. \"warehouse_manager\".");

        return null;
    }

    [GeneratedRegex("^[a-z][a-z0-9]*(_[a-z0-9]+)*$")]
    private static partial Regex Format();
}
