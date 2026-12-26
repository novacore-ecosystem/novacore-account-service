namespace NovaCore.Accounts.Application.Features.Members.Commands.SetMemberDisabled;

public sealed record SetMemberDisabledCommand(
    Guid Id,
    bool Disabled) : ICommand;
