namespace NovaCore.Accounts.Application.Features.Users.Commands.UpdateAvatar;

public sealed class UpdateAvatarValidator : AbstractValidator<UpdateAvatarCommand>
{
    public UpdateAvatarValidator()
    {
        RuleFor(x => x.MediaId)
            .NotEmpty();
    }
}
