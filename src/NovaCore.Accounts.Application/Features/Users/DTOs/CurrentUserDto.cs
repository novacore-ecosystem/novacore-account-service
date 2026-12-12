namespace NovaCore.Accounts.Application.Features.Users.DTOs;

public sealed record CurrentUserDto(
    UserDetailDto User,
    string Email,
    string[] Permissions);
