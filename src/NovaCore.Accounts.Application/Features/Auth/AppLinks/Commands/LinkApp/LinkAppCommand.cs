namespace NovaCore.Accounts.Application.Features.Auth.AppLinks.Commands.LinkApp;

public sealed record LinkAppCommand(
    string Identifier,
    string Password,
    string AppPassword,
    string IpAddress,
    string? UserAgent,
    string? ClientKey) : ICommand;
