using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.Accounts.Persistence.Contexts.Auth.Accounts.Repositories;
using NovaCore.BuildingBlock.Persistence;

namespace NovaCore.Accounts.Persistence.Contexts.Auth.Accounts.Write;

public sealed class AccountWriteService(IAccountRepository repository) : IAccountWriteService, IPersistenceService
{
    public async Task AddAsync(
        Account account,
        CancellationToken ct = default)
    {
        await repository.AddAsync(account, ct);
    }

    public async Task UpdateAsync(
        Guid id,
        Action<Account> change,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            change,
            ct);
    }
}
