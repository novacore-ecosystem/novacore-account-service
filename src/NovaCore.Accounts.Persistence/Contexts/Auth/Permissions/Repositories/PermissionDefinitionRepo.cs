using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Permissions;

namespace NovaCore.Accounts.Persistence.Contexts.Auth.Permissions.Repositories;

public sealed class PermissionDefinitionRepo(AccountsDbContext context)
    : AccountsBaseRepository<PermissionDefinition>(context), IPermissionDefinitionRepository
{
}
