namespace NovaCore.Accounts.Application.Features.Auth.Roles.DTOs;

public sealed record RoleRowDto(
    Guid Id,
    string Name,
    string? Description,
    bool IsStatic,
    int PermissionCount,
    int MemberCount);

public sealed record RoleRowPageDto(
    RoleRowDto[] Items,
    int Total,
    int PageNumber,
    int PageSize);
