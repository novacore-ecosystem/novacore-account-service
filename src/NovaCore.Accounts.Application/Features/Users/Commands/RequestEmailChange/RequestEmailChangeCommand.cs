namespace NovaCore.Accounts.Application.Features.Users.Commands.RequestEmailChange;

public sealed record RequestEmailChangeCommand(
    string NewEmail,
    string Password) : ICommand;
