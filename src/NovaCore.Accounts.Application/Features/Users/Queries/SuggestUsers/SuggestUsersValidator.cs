namespace NovaCore.Accounts.Application.Features.Users.Queries.SuggestUsers;

public sealed class SuggestUsersValidator : AbstractValidator<SuggestUsersQuery>
{
    public SuggestUsersValidator()
    {
        RuleFor(x => x.Keyword)
            .NotEmpty()
            .MinimumLength(2)
            .MaximumLength(100);

        RuleFor(x => x.Limit)
            .InclusiveBetween(1, 20);

        RuleFor(x => x.RoleCodes)
            .Must(HasFewRoles)
            .WithMessage("At most 10 roles can be given.");
    }

    private static bool HasFewRoles(
        string[] roleCodes) => roleCodes.Length <= 10;
}
