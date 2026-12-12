using NovaCore.BuildingBlock.Persistence.Repository;

namespace NovaCore.Accounts.Persistence.Contexts.Auth.Permissions.Repositories;

public interface IPermissionGroupRepository : IRepository<PermissionGroup, Guid>
{
}
