namespace NovaCore.Accounts.Application.Features.Auth.Roles.Queries.GetAppRegistrationRoles;

public sealed record GetAppRegistrationRolesQuery(Guid AppId) : IQuery<Guid[]>;
