namespace NovaCore.Accounts.Application.Features.Auth.Passwords.Commands.ResetPassword;

public sealed record ResetPasswordCommand(
    string Identifier,
    string Code,
    string NewPassword) : ICommand;
