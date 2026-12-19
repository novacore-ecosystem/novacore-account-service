namespace NovaCore.Accounts.Persistence.Contexts.Auth.Accounts.Repositories;

public sealed class LoginHistoryRepo(AccountsDbContext context)
    : AccountsBaseRepository<LoginHistory>(context), ILoginHistoryRepository
{
}
