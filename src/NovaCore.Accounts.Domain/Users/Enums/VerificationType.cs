namespace NovaCore.Accounts.Domain.Users.Enums;

/// <summary>
/// What is being verified.
/// </summary>
public enum VerificationType : short
{
    /// <summary>Email address.</summary>
    Email = 1,
    /// <summary>Phone number.</summary>
    Phone = 2,
    /// <summary>Identity document.</summary>
    Identity = 3,
    /// <summary>Business registration.</summary>
    Business = 4,
    /// <summary>Postal address.</summary>
    Address = 5,
}
