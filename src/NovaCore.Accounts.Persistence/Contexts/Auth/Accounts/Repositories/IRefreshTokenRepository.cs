using NovaCore.BuildingBlock.Persistence.Repository;

namespace NovaCore.Accounts.Persistence.Contexts.Auth.Accounts.Repositories;

public interface IRefreshTokenRepository : IRepository<RefreshToken, Guid>
{
}
