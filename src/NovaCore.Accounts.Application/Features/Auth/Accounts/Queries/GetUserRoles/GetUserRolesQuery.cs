namespace NovaCore.Accounts.Application.Features.Auth.Accounts.Queries.GetUserRoles;

public sealed record GetUserRolesQuery(Guid UserId) : IQuery<string[]>;
