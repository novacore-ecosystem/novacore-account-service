using NovaCore.Accounts.Application.Features.Auth.Accounts.DTOs;

namespace NovaCore.Accounts.Application.Features.Users.DTOs;

public sealed record CurrentUserDetailDto(
    UserDetailDto User,
    string Email,
    string? PendingEmail,
    bool EmailConfirmed,
    RoleRefDto[] Roles);
