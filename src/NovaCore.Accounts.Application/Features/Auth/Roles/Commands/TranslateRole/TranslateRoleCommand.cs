namespace NovaCore.Accounts.Application.Features.Auth.Roles.Commands.TranslateRole;

public sealed record TranslateRoleCommand(
    Guid Id,
    string LanguageCode,
    string DisplayName,
    string? Description) : ICommand;
