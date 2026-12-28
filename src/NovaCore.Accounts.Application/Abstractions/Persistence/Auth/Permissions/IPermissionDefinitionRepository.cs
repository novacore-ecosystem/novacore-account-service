using NovaCore.BuildingBlock.Persistence.Repository;
using NovaCore.Accounts.Domain.Auth.Permissions;

namespace NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Permissions;

public interface IPermissionDefinitionRepository : ICrudRepository<PermissionDefinition, Guid>
{
}
