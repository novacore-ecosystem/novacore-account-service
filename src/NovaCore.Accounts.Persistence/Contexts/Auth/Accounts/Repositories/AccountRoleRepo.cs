using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.BuildingBlock.Persistence.Ef.Repository;

namespace NovaCore.Accounts.Persistence.Contexts.Auth.Accounts.Repositories;

public sealed class AccountRoleRepo(AccountsDbContext context)
    : GenericRepository<AccountsDbContext, AccountRole>(context), IAccountRoleRepository
{
}
