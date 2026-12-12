namespace NovaCore.Accounts.Domain.Users.Enums;

/// <summary>
/// Kind of user.
/// </summary>
public enum UserType : short
{
    /// <summary>Buys from the platform.</summary>
    Customer = 1,
    /// <summary>Works for the tenant.</summary>
    Employee = 2,
    /// <summary>Administers the tenant.</summary>
    Administrator = 3,
    /// <summary>Supplies goods.</summary>
    Supplier = 4,
    /// <summary>Sells on the platform.</summary>
    Seller = 5,
    /// <summary>Internal.</summary>
    System = 6,
}
