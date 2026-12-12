using NovaCore.Accounts.Application.Common.Validation;

namespace NovaCore.Accounts.Application.Features.Users.Commands.UpdateBasicInfo;

public sealed class UpdateBasicInfoValidator : AbstractValidator<UpdateBasicInfoCommand>
{
    public UpdateBasicInfoValidator()
    {
        RuleFor(x => x.DisplayName)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.PhoneNumber)
            .IsPhoneNumber();
    }
}
