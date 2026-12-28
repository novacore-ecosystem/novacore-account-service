using NovaCore.BuildingBlock.Persistence.Repository;
using NovaCore.Accounts.Domain.Auth.Accounts;

namespace NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;

public interface ISessionRepository : ICrudRepository<Session, Guid>
{
}
