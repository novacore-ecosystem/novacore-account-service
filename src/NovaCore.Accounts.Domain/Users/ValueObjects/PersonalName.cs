namespace NovaCore.Accounts.Domain.Users.ValueObjects;

/// <summary>
/// Name of a person
/// </summary>
public sealed class PersonalName : ValueObject
{
    /// <summary>Given name</summary>
    public string FirstName { get; }
    /// <summary>Middle name</summary>
    public string? MiddleName { get; }
    /// <summary>Family name</summary>
    public string LastName { get; }
    /// <summary>Complete name as the person writes it</summary>
    public string FullName { get; }

    private PersonalName(
        string firstName,
        string? middleName,
        string lastName,
        string fullName)
    {
        FirstName = firstName;
        MiddleName = middleName;
        LastName = lastName;
        FullName = fullName;
    }

    /// <summary>
    /// Creates a name; the full name is composed when not given
    /// </summary>
    /// <param name="firstName">Given name</param>
    /// <param name="middleName">Middle name</param>
    /// <param name="lastName">Family name</param>
    /// <param name="fullName">Complete name</param>
    /// <returns>The name</returns>
    public static PersonalName Create(
        string firstName,
        string? middleName,
        string lastName,
        string? fullName = null)
    {
        Guard.NotEmpty(firstName, "First name");
        Guard.NotEmpty(lastName, "Last name");

        return new PersonalName(
            firstName.Trim(),
            middleName?.Trim(),
            lastName.Trim(),
            string.IsNullOrWhiteSpace(fullName)
                ? string.Join(
                    ' ',
                    new[] { firstName, middleName, lastName }
                        .Where(x => !string.IsNullOrWhiteSpace(x))
                        .Select(x => x!.Trim()))
                : fullName.Trim());
    }

    /// <inheritdoc />
    public override IEnumerable<object> GetEqualityComponents()
    {
        yield return FirstName;
        yield return MiddleName ?? string.Empty;
        yield return LastName;
        yield return FullName;
    }

    /// <inheritdoc />
    public override string ToString() => FullName;
}
