namespace NovaCore.Accounts.Application.Features.Auth.Passwords.Commands.ForgotPassword;

public sealed record ForgotPasswordCommand(string Identifier) : ICommand;
