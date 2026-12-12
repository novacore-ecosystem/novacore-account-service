namespace NovaCore.Accounts.Application.Features.Auth.Roles.Commands.SetRoleStatic;

public sealed record SetRoleStaticCommand(
    Guid Id,
    bool IsStatic) : ICommand;
