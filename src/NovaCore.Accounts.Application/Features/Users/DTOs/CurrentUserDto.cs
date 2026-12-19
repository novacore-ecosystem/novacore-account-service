using NovaCore.Accounts.Domain.Users.Enums;

namespace NovaCore.Accounts.Application.Features.Users.DTOs;

public sealed record CurrentUserDto(
    Guid Id,
    string Username,
    string DisplayName,
    Guid? AvatarMediaId,
    string Email,
    bool EmailConfirmed,
    UserStatus Status,
    bool IsProfileCompleted,
    bool IsRoot,
    string[] Roles,
    string[] Permissions);
