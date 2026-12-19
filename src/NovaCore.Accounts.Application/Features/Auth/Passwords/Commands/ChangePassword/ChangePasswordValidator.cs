namespace NovaCore.Accounts.Application.Features.Auth.Passwords.Commands.ChangePassword;

public sealed class ChangePasswordValidator : AbstractValidator<ChangePasswordCommand>
{
    public ChangePasswordValidator()
    {
        RuleFor(x => x.CurrentPassword)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.NewPassword)
            .NotEmpty()
            .MinimumLength(8)
            .MaximumLength(200);

        RuleFor(x => x)
            .Must(HasDifferentPasswords)
            .WithMessage("The new password must differ from the current one.");
    }

    private static bool HasDifferentPasswords(ChangePasswordCommand command)
        => command.CurrentPassword != command.NewPassword;
}
