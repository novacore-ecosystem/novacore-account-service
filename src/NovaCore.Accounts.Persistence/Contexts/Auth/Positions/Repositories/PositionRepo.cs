using NovaCore.Accounts.Persistence.Engine;

namespace NovaCore.Accounts.Persistence.Contexts.Auth.Positions.Repositories;

public sealed class PositionRepo(AccountsDbContext context)
    : AccountsBaseRepository<Position>(context), IPositionRepository
{
}
