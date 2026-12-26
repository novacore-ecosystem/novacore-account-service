namespace NovaCore.Accounts.Application.Features.Auth.Invitations.Commands.CreateFirstAdmin;

public sealed record CreateFirstAdminCommand(
    Guid AppId,
    string Email,
    string Name) : ICommand<Guid>;
