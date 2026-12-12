using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.Accounts.Persistence.Contexts.Auth.Accounts.Repositories;
using NovaCore.BuildingBlock.Persistence;

namespace NovaCore.Accounts.Persistence.Contexts.Auth.Accounts.Write;

public sealed class AccountAppWriteService(IAccountAppRepository repository) : IAccountAppWriteService, IPersistenceService
{
    public async Task AddAsync(
        AccountApp link,
        CancellationToken ct = default)
    {
        await repository.AddAsync(link, ct);
    }

    public async Task UpdateAsync(
        Guid id,
        Action<AccountApp> change,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            change,
            ct);
    }
}
