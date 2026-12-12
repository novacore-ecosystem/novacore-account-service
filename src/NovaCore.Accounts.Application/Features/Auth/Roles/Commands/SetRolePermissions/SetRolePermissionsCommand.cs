namespace NovaCore.Accounts.Application.Features.Auth.Roles.Commands.SetRolePermissions;

public sealed record SetRolePermissionsCommand(
    Guid Id,
    string[] Permissions) : ICommand;
