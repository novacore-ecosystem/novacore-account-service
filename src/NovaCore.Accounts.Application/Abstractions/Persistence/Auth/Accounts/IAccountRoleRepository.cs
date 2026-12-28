using NovaCore.Accounts.Domain.Auth.Accounts;
using NovaCore.BuildingBlock.Persistence.Repository;

namespace NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;

public interface IAccountRoleRepository : ICrudRepository<AccountRole>
{
}
