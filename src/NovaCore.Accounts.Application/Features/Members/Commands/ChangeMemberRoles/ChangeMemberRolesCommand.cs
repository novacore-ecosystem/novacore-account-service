namespace NovaCore.Accounts.Application.Features.Members.Commands.ChangeMemberRoles;

public sealed record ChangeMemberRolesCommand(
    Guid Id,
    Guid[] Grant,
    Guid[] Revoke) : ICommand;
