using NovaCore.Accounts.Application.Features.Users.DTOs;

namespace NovaCore.Accounts.Application.Features.Users.Queries.GetUserById;

public sealed record GetUserByIdQuery(Guid Id) : IQuery<UserDetailDto>;
