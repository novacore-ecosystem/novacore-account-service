namespace NovaCore.Accounts.Application.Features.Auth.Registration.Commands.Register;

public sealed record RegisterCommand(
    string Username,
    string Email,
    string Password,
    string FirstName,
    string? MiddleName,
    string LastName) : ICommand<Guid>;
