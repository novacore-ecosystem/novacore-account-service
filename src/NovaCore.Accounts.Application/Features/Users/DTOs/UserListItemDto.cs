using NovaCore.Accounts.Domain.Users.Enums;

namespace NovaCore.Accounts.Application.Features.Users.DTOs;

public sealed record UserListItemDto(
    Guid Id,
    string Username,
    string DisplayName,
    UserStatus Status,
    string? Email);

public sealed record UserSearchResult(
    UserListItemDto[] Items,
    int Total);
