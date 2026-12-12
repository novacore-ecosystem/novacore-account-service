namespace NovaCore.Accounts.Application.Features.Auth.Roles.Commands.SetRoleDefault;

public sealed record SetRoleDefaultCommand(
    Guid Id,
    bool IsDefault) : ICommand;
