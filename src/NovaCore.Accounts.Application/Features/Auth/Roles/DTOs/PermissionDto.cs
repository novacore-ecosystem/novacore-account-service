namespace NovaCore.Accounts.Application.Features.Auth.Roles.DTOs;

public sealed record PermissionDto(
    string Key,
    string GroupCode,
    string Status);
