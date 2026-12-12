namespace NovaCore.Accounts.Application.Features.Auth.Authentication.Commands.Logout;

public sealed record LogoutCommand(string RefreshToken) : ICommand;
