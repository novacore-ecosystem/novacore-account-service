namespace NovaCore.Accounts.Domain.Users.ValueObjects;

/// <summary>
/// Person who receives deliveries at an address.
/// </summary>
public sealed class Receiver : ValueObject
{
    /// <summary>Full name.</summary>
    public string FullName { get; }
    /// <summary>Phone number.</summary>
    public string PhoneNumber { get; }
    /// <summary>Company name.</summary>
    public string? Company { get; }

    private Receiver(
        string fullName,
        string phoneNumber,
        string? company)
    {
        FullName = fullName;
        PhoneNumber = phoneNumber;
        Company = company;
    }

    /// <summary>
    /// Creates a receiver.
    /// </summary>
    /// <param name="fullName">Full name</param>
    /// <param name="phoneNumber">Phone number</param>
    /// <param name="company">Company name</param>
    /// <returns>The receiver</returns>
    public static Receiver Create(
        string fullName,
        string phoneNumber,
        string? company = null)
    {
        Guard.NotEmpty(fullName, "Receiver full name");
        Guard.NotEmpty(phoneNumber, "Receiver phone number");

        return new Receiver(
            fullName.Trim(),
            phoneNumber.Trim(),
            company?.Trim());
    }

    /// <inheritdoc />
    public override IEnumerable<object> GetEqualityComponents()
    {
        yield return FullName;
        yield return PhoneNumber;
        yield return Company ?? string.Empty;
    }

    /// <inheritdoc />
    public override string ToString() => $"{FullName} ({PhoneNumber})";
}
