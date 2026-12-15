namespace NovaCore.Accounts.Application.Features.Auth.Passwords.Commands.ChangePassword;

public sealed record ChangePasswordCommand(
    string CurrentPassword,
    string NewPassword) : ICommand;
