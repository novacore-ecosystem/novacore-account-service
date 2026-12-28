using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Roles;

namespace NovaCore.Accounts.Persistence.Contexts.Auth.Roles.Repositories;

public sealed class RoleRepo(AccountsDbContext context)
    : AccountsBaseRepository<Role>(context), IRoleRepository
{
}
