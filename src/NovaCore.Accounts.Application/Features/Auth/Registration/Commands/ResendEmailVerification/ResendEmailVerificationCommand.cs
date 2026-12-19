namespace NovaCore.Accounts.Application.Features.Auth.Registration.Commands.ResendEmailVerification;

public sealed record ResendEmailVerificationCommand(
    string Identifier) : ICommand;
