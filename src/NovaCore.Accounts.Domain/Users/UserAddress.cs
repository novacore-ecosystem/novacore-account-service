namespace NovaCore.Accounts.Domain.Users;

/// <summary>
/// Saved postal address of a user.
/// </summary>
public sealed class UserAddress : BaseEntity<Guid>, IAuditable
{
    /// <summary>User the address belongs to.</summary>
    public Guid UserId { get; private set; }
    /// <summary>Name given by the user.</summary>
    public string Label { get; private set; } = string.Empty;
    /// <summary>Person who receives deliveries.</summary>
    public Receiver Receiver { get; private set; } = null!;
    /// <summary>Postal address.</summary>
    public Address Address { get; private set; } = null!;
    /// <summary>Point on the map.</summary>
    public GeoLocation? GeoLocation { get; private set; }
    /// <summary>Building name.</summary>
    public string? Building { get; private set; }
    /// <summary>Apartment number.</summary>
    public string? Apartment { get; private set; }
    /// <summary>Floor.</summary>
    public string? Floor { get; private set; }
    /// <summary>Note for the courier.</summary>
    public string? DeliveryInstruction { get; private set; }
    /// <summary>Purpose.</summary>
    public AddressType AddressType { get; private set; }
    /// <summary>Whether deliveries go here by default.</summary>
    public bool IsDefaultShipping { get; private set; }
    /// <summary>Whether invoices go here by default.</summary>
    public bool IsDefaultBilling { get; private set; }
    /// <summary>Whether the address was checked.</summary>
    public bool IsVerified { get; private set; }

    private UserAddress()
    {
    }

    /// <summary>
    /// Creates an unverified address.
    /// </summary>
    /// <param name="userId">User id</param>
    /// <param name="label">Name given by the user</param>
    /// <param name="receiver">Person who receives deliveries</param>
    /// <param name="address">Postal address</param>
    /// <param name="addressType">Purpose</param>
    /// <returns>The address</returns>
    internal static UserAddress Create(
        Guid userId,
        string label,
        Receiver receiver,
        Address address,
        AddressType addressType)
    {
        Guard.NotEmpty(label, "Address label");

        return new UserAddress
        {
            Id = Guid.CreateVersion7(),
            UserId = userId,
            Label = label,
            Receiver = receiver,
            Address = address,
            AddressType = addressType,
        };
    }

    // ============================================================================
    // Details
    // Content, defaults and verification.
    // ============================================================================
    #region Details

    /// <summary>
    /// Replaces the content and drops the verification.
    /// </summary>
    /// <param name="label">Name given by the user</param>
    /// <param name="receiver">Person who receives deliveries</param>
    /// <param name="address">Postal address</param>
    /// <param name="addressType">Purpose</param>
    /// <param name="building">Building name</param>
    /// <param name="apartment">Apartment number</param>
    /// <param name="floor">Floor</param>
    /// <param name="deliveryInstruction">Note for the courier</param>
    /// <param name="geoLocation">Point on the map</param>
    internal void Update(
        string label,
        Receiver receiver,
        Address address,
        AddressType addressType,
        string? building,
        string? apartment,
        string? floor,
        string? deliveryInstruction,
        GeoLocation? geoLocation)
    {
        Guard.NotEmpty(label, "Address label");

        Label = label;
        Receiver = receiver;
        Address = address;
        AddressType = addressType;
        Building = building;
        Apartment = apartment;
        Floor = floor;
        DeliveryInstruction = deliveryInstruction;
        GeoLocation = geoLocation;
        IsVerified = false;
    }

    /// <summary>
    /// Sets or clears the default for deliveries.
    /// </summary>
    /// <param name="isDefault">Is the default</param>
    internal void SetDefaultShipping(bool isDefault) => IsDefaultShipping = isDefault;

    /// <summary>
    /// Sets or clears the default for invoices.
    /// </summary>
    /// <param name="isDefault">Is the default</param>
    internal void SetDefaultBilling(bool isDefault) => IsDefaultBilling = isDefault;

    /// <summary>
    /// Marks the address as checked.
    /// </summary>
    internal void Verify() => IsVerified = true;

    #endregion
}
