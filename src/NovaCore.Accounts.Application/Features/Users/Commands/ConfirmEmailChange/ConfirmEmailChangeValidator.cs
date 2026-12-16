namespace NovaCore.Accounts.Application.Features.Users.Commands.ConfirmEmailChange;

public sealed class ConfirmEmailChangeValidator : AbstractValidator<ConfirmEmailChangeCommand>
{
    public ConfirmEmailChangeValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty()
            .MaximumLength(20);
    }
}
