using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Roles;
using NovaCore.BuildingBlock.Persistence.Ef.Repository;

namespace NovaCore.Accounts.Persistence.Contexts.Auth.Roles.Repositories;

public sealed class AppRegistrationRoleRepo(AccountsDbContext context)
    : GenericRepository<AccountsDbContext, AppRegistrationRole>(context), IAppRegistrationRoleRepository
{
}
