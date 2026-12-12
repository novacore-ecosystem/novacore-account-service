namespace NovaCore.Accounts.Domain.Auth.ValueObjects;

/// <summary>
/// Unique code of a position.
/// </summary>
public sealed class PositionCode : SnakeCaseCode
{
    private PositionCode(string value) : base(value)
    {
    }

    /// <summary>
    /// Creates a normalized value.
    /// </summary>
    /// <param name="value">Raw value</param>
    /// <returns>The value object</returns>
    public static PositionCode Create(string value) => new(Validate(value, "Position code"));
}
