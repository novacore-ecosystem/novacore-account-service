namespace NovaCore.Accounts.Application.Features.Auth.Invitations.Commands.AcceptInvitation;

public sealed record AcceptInvitationCommand(
    string Identifier,
    string Code,
    string? Password) : ICommand;
