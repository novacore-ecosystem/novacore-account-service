using NovaCore.Accounts.Domain.Users.Enums;

namespace NovaCore.Accounts.Application.Features.Users.Commands.UpdateProfile;

public sealed record UpdateProfileCommand(
    string FirstName,
    string? MiddleName,
    string LastName,
    DateOnly? Birthday,
    Gender Gender,
    string? Biography,
    string? Occupation,
    string? Company,
    string? Website,
    string? Language,
    string? TimeZone,
    string? CountryCode) : ICommand;
