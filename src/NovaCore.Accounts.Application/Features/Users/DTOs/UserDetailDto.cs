using NovaCore.Accounts.Domain.Users.Enums;

namespace NovaCore.Accounts.Application.Features.Users.DTOs;

public sealed record UserDetailDto(
    Guid Id,
    string Username,
    string DisplayName,
    UserStatus Status,
    UserType UserType,
    string? FirstName,
    string? MiddleName,
    string? LastName,
    DateOnly? Birthday,
    Gender? Gender,
    string? Biography,
    string? Occupation,
    string? Company,
    string? Website,
    string? Language,
    string? TimeZone,
    string? CountryCode,
    string? PhoneNumber,
    bool IsProfileCompleted,
    Guid? AvatarMediaId);
