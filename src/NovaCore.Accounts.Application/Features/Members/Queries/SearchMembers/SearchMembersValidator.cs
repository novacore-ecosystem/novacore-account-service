namespace NovaCore.Accounts.Application.Features.Members.Queries.SearchMembers;

public sealed class SearchMembersValidator : AbstractValidator<SearchMembersQuery>
{
    public SearchMembersValidator()
    {
        RuleFor(x => x.Search).MaximumLength(100);
        RuleFor(x => x.PageNumber).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}
