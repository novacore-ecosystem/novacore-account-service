namespace NovaCore.Accounts.Application.Features.Auth.AppLinks.Commands.ChangeAppPassword;

public sealed record ChangeAppPasswordCommand(
    string? NewPassword,
    string? ClientKey) : ICommand;
