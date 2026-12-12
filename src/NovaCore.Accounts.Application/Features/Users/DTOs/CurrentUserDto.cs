using NovaCore.Accounts.Application.Features.Auth.Accounts.DTOs;

namespace NovaCore.Accounts.Application.Features.Users.DTOs;

public sealed record CurrentUserDto(
    UserDetailDto User,
    string Email,
    bool IsRoot,
    RoleRefDto[] Roles,
    string[] Permissions);
