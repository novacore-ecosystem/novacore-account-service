namespace NovaCore.Accounts.Application.Features.Auth.Roles.DTOs;

public sealed record RoleTranslationDto(
    string LanguageCode,
    string DisplayName,
    string? Description);
