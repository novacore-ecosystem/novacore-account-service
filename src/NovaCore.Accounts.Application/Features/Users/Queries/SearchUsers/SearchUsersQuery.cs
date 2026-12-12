using NovaCore.Accounts.Application.Features.Users.DTOs;

namespace NovaCore.Accounts.Application.Features.Users.Queries.SearchUsers;

public sealed record SearchUsersQuery(
    string? Keyword,
    int Page,
    int PageSize) : IQuery<UserSearchResult>;
