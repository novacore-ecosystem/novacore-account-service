namespace NovaCore.Accounts.Application.Features.Users.Commands.DeleteUser;

public sealed record DeleteUserCommand(Guid Id) : ICommand;
