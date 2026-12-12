namespace NovaCore.Accounts.Application.Features.Auth.Roles.DTOs;

public sealed record RoleDetailDto(
    Guid Id,
    string Code,
    string Name,
    string? Description,
    bool IsStatic,
    bool IsDefault,
    string[] Permissions,
    RoleTranslationDto[] Translations);
