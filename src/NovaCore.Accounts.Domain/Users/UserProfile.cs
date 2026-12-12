namespace NovaCore.Accounts.Domain.Users;

/// <summary>
/// Personal details of a user.
/// </summary>
public sealed class UserProfile : BaseEntity, IAuditable
{
    /// <summary>User the profile belongs to.</summary>
    public Guid UserId { get; private set; }
    /// <summary>Name of the person.</summary>
    public PersonalName PersonalName { get; private set; } = null!;
    /// <summary>Date of birth.</summary>
    public DateOnly? Birthday { get; private set; }
    /// <summary>Gender.</summary>
    public Gender Gender { get; private set; } = Gender.Unknown;
    /// <summary>Short self description.</summary>
    public string Biography { get; private set; } = string.Empty;
    /// <summary>Job title.</summary>
    public string? Occupation { get; private set; }
    /// <summary>Employer.</summary>
    public string? Company { get; private set; }
    /// <summary>Personal website.</summary>
    public string? Website { get; private set; }
    /// <summary>Preferred language.</summary>
    public LanguageCode? Language { get; private set; }
    /// <summary>Time zone id.</summary>
    public string? TimeZone { get; private set; }
    /// <summary>Country code.</summary>
    public string? CountryCode { get; private set; }

    private UserProfile()
    {
    }

    /// <summary>
    /// Creates a profile.
    /// </summary>
    /// <param name="userId">User id</param>
    /// <param name="personalName">Name of the person</param>
    /// <returns>The profile</returns>
    internal static UserProfile Create(
        Guid userId,
        PersonalName personalName)
        => new()
        {
            UserId = userId,
            PersonalName = personalName,
        };

    /// <summary>
    /// Replaces every detail.
    /// </summary>
    /// <param name="personalName">Name of the person</param>
    /// <param name="birthday">Date of birth</param>
    /// <param name="gender">Gender</param>
    /// <param name="biography">Short self description</param>
    /// <param name="occupation">Job title</param>
    /// <param name="company">Employer</param>
    /// <param name="website">Personal website</param>
    /// <param name="language">Preferred language</param>
    /// <param name="timeZone">Time zone id</param>
    /// <param name="countryCode">Country code</param>
    internal void Update(
        PersonalName personalName,
        DateOnly? birthday,
        Gender gender,
        string biography,
        string? occupation,
        string? company,
        string? website,
        LanguageCode? language,
        string? timeZone,
        string? countryCode)
    {
        PersonalName = personalName;
        Birthday = birthday;
        Gender = gender;
        Biography = biography;
        Occupation = occupation;
        Company = company;
        Website = website;
        Language = language;
        TimeZone = timeZone;
        CountryCode = countryCode;
    }
}
