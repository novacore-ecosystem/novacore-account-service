namespace NovaCore.Accounts.Application.Features.Auth.Invitations.Commands.InviteMember;

public sealed record InviteMemberCommand(
    string Email,
    string Name,
    Guid[] RoleIds) : ICommand<Guid>;
