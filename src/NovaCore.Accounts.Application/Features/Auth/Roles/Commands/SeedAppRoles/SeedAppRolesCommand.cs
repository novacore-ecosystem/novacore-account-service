namespace NovaCore.Accounts.Application.Features.Auth.Roles.Commands.SeedAppRoles;

public sealed record SeedAppRolesCommand(Guid AppId) : ICommand;
