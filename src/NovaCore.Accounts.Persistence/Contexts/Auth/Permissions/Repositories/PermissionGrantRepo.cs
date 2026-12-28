using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Permissions;

namespace NovaCore.Accounts.Persistence.Contexts.Auth.Permissions.Repositories;

public sealed class PermissionGrantRepo(AccountsDbContext context)
    : AccountsBaseRepository<PermissionGrant>(context), IPermissionGrantRepository
{
}
