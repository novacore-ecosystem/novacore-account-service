namespace NovaCore.Accounts.Persistence.Contexts.Auth.Accounts.Repositories;

public sealed class AccountAppRepo(AccountsDbContext context)
    : AccountsBaseRepository<AccountApp>(context), IAccountAppRepository
{
}
