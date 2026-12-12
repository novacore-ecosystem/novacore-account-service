namespace NovaCore.Accounts.Domain.Users.Enums;

/// <summary>
/// Gender of a person.
/// </summary>
public enum Gender : byte
{
    /// <summary>Not given.</summary>
    Unknown = 1,
    /// <summary>Male.</summary>
    Male = 2,
    /// <summary>Female.</summary>
    Female = 3,
    /// <summary>Anything else.</summary>
    Other = 4,
}
