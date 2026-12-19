namespace NovaCore.Accounts.Application.Features.Users.DTOs;

public sealed record UserSuggestionDto(
    Guid Id,
    string Username,
    string DisplayName,
    Guid? AvatarMediaId);
