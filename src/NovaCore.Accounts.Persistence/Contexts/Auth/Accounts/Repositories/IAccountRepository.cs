using NovaCore.BuildingBlock.Persistence.Repository;

namespace NovaCore.Accounts.Persistence.Contexts.Auth.Accounts.Repositories;

public interface IAccountRepository : IRepository<Account, Guid>
{
}
