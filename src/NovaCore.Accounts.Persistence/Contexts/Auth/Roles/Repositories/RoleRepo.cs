using NovaCore.Accounts.Persistence.Engine;

namespace NovaCore.Accounts.Persistence.Contexts.Auth.Roles.Repositories;

public sealed class RoleRepo(AccountsDbContext context)
    : AccountsBaseRepository<Role>(context), IRoleRepository
{
}
