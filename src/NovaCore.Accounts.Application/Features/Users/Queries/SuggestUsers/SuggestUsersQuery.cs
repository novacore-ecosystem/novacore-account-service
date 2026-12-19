using NovaCore.Accounts.Application.Features.Users.DTOs;

namespace NovaCore.Accounts.Application.Features.Users.Queries.SuggestUsers;

public sealed record SuggestUsersQuery(
    string Keyword,
    string[] RoleCodes,
    int Limit) : IQuery<UserSuggestionDto[]>;
