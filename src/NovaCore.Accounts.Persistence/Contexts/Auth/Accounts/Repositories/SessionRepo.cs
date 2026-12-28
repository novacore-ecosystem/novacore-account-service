using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;

namespace NovaCore.Accounts.Persistence.Contexts.Auth.Accounts.Repositories;

public sealed class SessionRepo(AccountsDbContext context)
    : AccountsBaseRepository<Session>(context), ISessionRepository
{
}
