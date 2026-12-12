namespace NovaCore.Accounts.Application.Features.Auth.Roles.Commands.UpdateRole;

public sealed record UpdateRoleCommand(
    Guid Id,
    string Name,
    string? Description) : ICommand;
