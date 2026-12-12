namespace NovaCore.Accounts.Domain.Users.Enums;

/// <summary>
/// Purpose of an address.
/// </summary>
public enum AddressType : short
{
    /// <summary>Home.</summary>
    Home = 1,
    /// <summary>Office.</summary>
    Office = 2,
    /// <summary>Warehouse.</summary>
    Warehouse = 3,
    /// <summary>Invoices.</summary>
    Billing = 4,
    /// <summary>Deliveries.</summary>
    Shipping = 5,
    /// <summary>Anything else.</summary>
    Other = 6,
}
