namespace NovaCore.Accounts.Application.Features.Users.Commands.ChangeUsername;

public sealed record ChangeUsernameCommand(string Username) : ICommand;
