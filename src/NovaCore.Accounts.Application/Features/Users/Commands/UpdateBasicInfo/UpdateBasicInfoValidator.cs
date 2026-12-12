using NovaCore.Accounts.Application.Common.Validation;

namespace NovaCore.Accounts.Application.Features.Users.Commands.UpdateBasicInfo;

public sealed class UpdateBasicInfoValidator : AbstractValidator<UpdateBasicInfoCommand>
{
    public UpdateBasicInfoValidator()
    {
        RuleFor(x => x.DisplayName)
            .NotEmpty()
            .MaximumLength(200)
            .When(x => x.DisplayName is not null);

        RuleFor(x => x.PhoneNumber)
            .IsPhoneNumber();
    }
}
