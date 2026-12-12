namespace NovaCore.Accounts.Application.Features.Auth.Roles.DTOs;

public sealed record RoleDetailDto(
    Guid Id,
    string Code,
    string Name,
    string? Description,
    bool IsSystemRole,
    string[] Permissions);
