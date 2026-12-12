namespace NovaCore.Accounts.Application.Features.Auth.Registration.Commands.ResendEmailVerification;

public sealed class ResendEmailVerificationValidator : AbstractValidator<ResendEmailVerificationCommand>
{
    public ResendEmailVerificationValidator()
    {
        RuleFor(x => x.Identifier).NotEmpty();
    }
}
