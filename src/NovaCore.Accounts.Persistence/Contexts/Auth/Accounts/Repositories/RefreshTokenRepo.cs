using NovaCore.Accounts.Persistence.Engine;

namespace NovaCore.Accounts.Persistence.Contexts.Auth.Accounts.Repositories;

public sealed class RefreshTokenRepo(AccountsDbContext context)
    : AccountsBaseRepository<RefreshToken>(context), IRefreshTokenRepository
{
}
