namespace NovaCore.Accounts.Application.Features.Auth.Roles.Commands.CreateRole;

public sealed record CreateRoleCommand(
    string Code,
    string Name,
    string? Description,
    bool IsDefault = false,
    bool IsStatic = false) : ICommand<Guid>;
