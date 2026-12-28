using NovaCore.Accounts.Domain.Auth.Roles;
using NovaCore.BuildingBlock.Persistence.Repository;

namespace NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Roles;

public interface IAppRegistrationRoleRepository : ICrudRepository<AppRegistrationRole>
{
}
