using NovaCore.Accounts.Persistence.Engine;

namespace NovaCore.Accounts.Persistence.Contexts.Auth.Permissions.Repositories;

public sealed class PermissionDefinitionRepo(AccountsDbContext context)
    : AccountsBaseRepository<PermissionDefinition>(context), IPermissionDefinitionRepository
{
}
