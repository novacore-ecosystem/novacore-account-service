namespace NovaCore.Accounts.Domain.Users.ValueObjects;

/// <summary>
/// Postal address
/// </summary>
public sealed class Address : ValueObject
{
    /// <summary>Country</summary>
    public string Country { get; }
    /// <summary>Province or state</summary>
    public string? Province { get; }
    /// <summary>District</summary>
    public string? District { get; }
    /// <summary>Ward</summary>
    public string? Ward { get; }
    /// <summary>Street and number</summary>
    public string Street { get; }
    /// <summary>Postal code</summary>
    public string? PostalCode { get; }

    private Address(
        string country,
        string? province,
        string? district,
        string? ward,
        string street,
        string? postalCode)
    {
        Country = country;
        Province = province;
        District = district;
        Ward = ward;
        Street = street;
        PostalCode = postalCode;
    }

    /// <summary>
    /// Creates an address
    /// </summary>
    /// <param name="country">Country</param>
    /// <param name="street">Street and number</param>
    /// <param name="province">Province or state</param>
    /// <param name="district">District</param>
    /// <param name="ward">Ward</param>
    /// <param name="postalCode">Postal code</param>
    /// <returns>The address</returns>
    public static Address Create(
        string country,
        string street,
        string? province = null,
        string? district = null,
        string? ward = null,
        string? postalCode = null)
    {
        Guard.NotEmpty(country, "Country");
        Guard.NotEmpty(street, "Street");

        return new Address(
            country.Trim(),
            province?.Trim(),
            district?.Trim(),
            ward?.Trim(),
            street.Trim(),
            postalCode?.Trim());
    }

    /// <inheritdoc />
    public override IEnumerable<object> GetEqualityComponents()
    {
        yield return Country;
        yield return Province ?? string.Empty;
        yield return District ?? string.Empty;
        yield return Ward ?? string.Empty;
        yield return Street;
        yield return PostalCode ?? string.Empty;
    }

    /// <inheritdoc />
    public override string ToString()
        => string.Join(
            ", ",
            new[] {
                Street,
                Ward,
                District,
                Province,
                Country,
                PostalCode,
            }.Where(x => !string.IsNullOrWhiteSpace(x)));
}
