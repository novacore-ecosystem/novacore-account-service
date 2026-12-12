namespace NovaCore.Accounts.Application.Features.Auth.Registration.Commands.Register;

public sealed record RegisterCommand(
    string Username,
    string Email,
    string Password,
    string? DisplayName,
    string? FirstName,
    string? MiddleName,
    string? LastName,
    string? PhoneNumber,
    string? ClientKey) : ICommand<Guid>;
