namespace NovaCore.Accounts.Application.Features.Auth.Roles.Queries.SearchRoleRows;

public sealed class SearchRoleRowsValidator : AbstractValidator<SearchRoleRowsQuery>
{
    public SearchRoleRowsValidator()
    {
        RuleFor(x => x.Search).MaximumLength(100);
        RuleFor(x => x.PageNumber).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}
