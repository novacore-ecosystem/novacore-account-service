namespace NovaCore.Accounts.Application.Features.Users.Commands.UpdateBasicInfo;

public sealed record UpdateBasicInfoCommand(
    string? DisplayName,
    string? PhoneNumber) : ICommand;
