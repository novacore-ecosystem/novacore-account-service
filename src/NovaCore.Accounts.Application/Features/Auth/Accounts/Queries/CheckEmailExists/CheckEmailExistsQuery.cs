namespace NovaCore.Accounts.Application.Features.Auth.Accounts.Queries.CheckEmailExists;

public sealed record CheckEmailExistsQuery(string Email) : IQuery<Guid?>;
