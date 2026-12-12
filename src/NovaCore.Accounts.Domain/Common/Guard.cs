namespace NovaCore.Accounts.Domain.Common;

/// <summary>
/// Shared argument checks of the domain.
/// </summary>
public static class Guard
{
    /// <summary>
    /// Throws when the text is empty.
    /// </summary>
    /// <param name="value">Text</param>
    /// <param name="label">Field name used in the error</param>
    public static void NotEmpty(
        string? value,
        string label)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw ExceptionFactory.RequiredField($"{label} cannot be empty.");
    }

    /// <summary>
    /// Throws when the id is empty.
    /// </summary>
    /// <param name="value">Id</param>
    /// <param name="label">Field name used in the error</param>
    public static void NotEmpty(
        Guid value,
        string label)
    {
        if (value == Guid.Empty)
            throw ExceptionFactory.RequiredField($"{label} cannot be empty.");
    }

    /// <summary>
    /// Throws when the number is below zero.
    /// </summary>
    /// <param name="value">Number</param>
    /// <param name="label">Field name used in the error</param>
    public static void NotNegative(
        int value,
        string label)
    {
        if (value < 0)
            throw ExceptionFactory.InvalidRange($"{label} cannot be negative.");
    }
}
