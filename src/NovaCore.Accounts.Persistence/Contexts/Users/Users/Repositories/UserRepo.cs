using NovaCore.Accounts.Persistence.Engine;

namespace NovaCore.Accounts.Persistence.Contexts.Users.Users.Repositories;

public sealed class UserRepo(AccountsDbContext context)
    : AccountsBaseRepository<User>(context), IUserRepository
{
}
