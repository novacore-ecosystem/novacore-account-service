namespace NovaCore.Accounts.Application.Features.Users.Commands.ChangeUsername;

public sealed class ChangeUsernameValidator : AbstractValidator<ChangeUsernameCommand>
{
    public ChangeUsernameValidator()
    {
        RuleFor(x => x.Username)
            .NotEmpty()
            .MaximumLength(50);
    }
}
