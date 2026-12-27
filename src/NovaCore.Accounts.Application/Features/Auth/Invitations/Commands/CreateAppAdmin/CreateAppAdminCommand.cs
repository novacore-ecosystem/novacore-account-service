namespace NovaCore.Accounts.Application.Features.Auth.Invitations.Commands.CreateAppAdmin;

public sealed record CreateAppAdminCommand(
    Guid AppId,
    string Email,
    string Name) : ICommand<Guid>;
