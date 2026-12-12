namespace NovaCore.Accounts.Application.Features.Users.Commands.ConfirmEmailChange;

public sealed record ConfirmEmailChangeCommand(string Code) : ICommand;
