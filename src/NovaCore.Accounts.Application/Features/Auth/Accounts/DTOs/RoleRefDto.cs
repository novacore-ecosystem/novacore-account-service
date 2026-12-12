namespace NovaCore.Accounts.Application.Features.Auth.Accounts.DTOs;

public sealed record RoleRefDto(
    Guid Id,
    string Code,
    string Name);
