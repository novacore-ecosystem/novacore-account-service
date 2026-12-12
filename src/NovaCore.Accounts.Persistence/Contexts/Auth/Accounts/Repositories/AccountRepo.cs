using NovaCore.Accounts.Persistence.Engine;

namespace NovaCore.Accounts.Persistence.Contexts.Auth.Accounts.Repositories;

public sealed class AccountRepo(AccountsDbContext context)
    : AccountsBaseRepository<Account>(context), IAccountRepository
{
}
