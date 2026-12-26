namespace NovaCore.Accounts.Application.Features.Members.Commands.SetMemberDisabled;

public sealed class SetMemberDisabledValidator : AbstractValidator<SetMemberDisabledCommand>
{
    public SetMemberDisabledValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();
    }
}
