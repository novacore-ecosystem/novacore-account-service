namespace NovaCore.Accounts.Application.Features.Users.DTOs;

public sealed record UserLookupDto(
    Guid Id,
    bool Found,
    string Email,
    string Username,
    string? FirstName,
    string? MiddleName,
    string? LastName,
    string DisplayName,
    string Status,
    string[] Roles);
