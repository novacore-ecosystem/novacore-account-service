using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Permissions;

namespace NovaCore.Accounts.Persistence.Contexts.Auth.Permissions.Repositories;

public sealed class PermissionGroupRepo(AccountsDbContext context)
    : AccountsBaseRepository<PermissionGroup>(context), IPermissionGroupRepository
{
}
