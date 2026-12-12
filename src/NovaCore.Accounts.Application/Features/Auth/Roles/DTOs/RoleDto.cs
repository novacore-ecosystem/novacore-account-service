namespace NovaCore.Accounts.Application.Features.Auth.Roles.DTOs;

public sealed record RoleDto(
    Guid Id,
    string Code,
    string Name,
    string? Description,
    bool IsStatic,
    bool IsPublic,
    bool IsDefault);
