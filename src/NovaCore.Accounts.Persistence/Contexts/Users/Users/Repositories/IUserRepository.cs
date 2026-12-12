using NovaCore.BuildingBlock.Persistence.Repository;

namespace NovaCore.Accounts.Persistence.Contexts.Users.Users.Repositories;

public interface IUserRepository : IRepository<User, Guid>
{
}
