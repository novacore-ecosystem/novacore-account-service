namespace NovaCore.Accounts.Application.Features.Auth.Roles.DTOs;

public sealed record StaticRoleSeed(
    string Code,
    string Name,
    string Description,
    bool IsDefault,
    string[] Permissions);
