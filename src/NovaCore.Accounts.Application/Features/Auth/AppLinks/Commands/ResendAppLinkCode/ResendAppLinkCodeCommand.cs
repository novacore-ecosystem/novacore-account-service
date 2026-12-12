namespace NovaCore.Accounts.Application.Features.Auth.AppLinks.Commands.ResendAppLinkCode;

public sealed record ResendAppLinkCodeCommand(
    string Identifier,
    string? ClientKey) : ICommand;
