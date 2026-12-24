namespace NovaCore.Accounts.Application.Features.Auth.Roles.Commands.SetAppRegistrationRoles;

public sealed record SetAppRegistrationRolesCommand(
    Guid AppId,
    Guid[] RoleIds) : ICommand;
