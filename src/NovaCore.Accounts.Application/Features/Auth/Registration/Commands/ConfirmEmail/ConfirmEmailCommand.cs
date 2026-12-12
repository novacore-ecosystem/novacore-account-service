namespace NovaCore.Accounts.Application.Features.Auth.Registration.Commands.ConfirmEmail;

public sealed record ConfirmEmailCommand(
    string Identifier,
    string Code) : ICommand;
