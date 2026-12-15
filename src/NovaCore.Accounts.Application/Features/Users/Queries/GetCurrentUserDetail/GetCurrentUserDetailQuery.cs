using NovaCore.Accounts.Application.Features.Users.DTOs;

namespace NovaCore.Accounts.Application.Features.Users.Queries.GetCurrentUserDetail;

public sealed record GetCurrentUserDetailQuery : IQuery<CurrentUserDetailDto>;
