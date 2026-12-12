using NovaCore.BuildingBlock.Application.Abstractions.Persistence;
using NovaCore.BuildingBlock.Persistence.Ef.PostgreSql;

namespace NovaCore.Accounts.Persistence.Engine.UnitOfWork;

public sealed class AccountsUnitOfWork(AccountsDbContext context)
    : PostgreSqlUnitOfWork<AccountsDbContext>(context), IUnitOfWork
{
}
