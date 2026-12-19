using NovaCore.BuildingBlock.Domain.Abstractions;
using NovaCore.BuildingBlock.Persistence.Ef.Repository;

namespace NovaCore.Accounts.Persistence.Contexts;

public abstract class AccountsBaseRepository<TEntity>(AccountsDbContext context)
    : EntityGenericRepository<AccountsDbContext, TEntity, Guid>(context)
    where TEntity : class, IEntity<Guid>
{
}
