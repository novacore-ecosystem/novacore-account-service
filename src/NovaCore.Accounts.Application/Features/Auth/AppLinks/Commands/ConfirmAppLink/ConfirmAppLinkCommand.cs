namespace NovaCore.Accounts.Application.Features.Auth.AppLinks.Commands.ConfirmAppLink;

public sealed record ConfirmAppLinkCommand(
    string Identifier,
    string Code,
    string? ClientKey) : ICommand;
