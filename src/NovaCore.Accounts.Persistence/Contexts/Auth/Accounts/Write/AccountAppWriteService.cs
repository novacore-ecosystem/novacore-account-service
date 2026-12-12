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

    public async Task<bool> ConfirmAsync(
        Guid id,
        string codeHash,
        int maxFailures,
        CancellationToken ct = default)
    {
        var confirmed = false;

        await UpdateAsync(id, link => confirmed = link.TryConfirm(codeHash, maxFailures), ct);

        return confirmed;
    }

    public async Task ResendCodeAsync(
        Guid id,
        string codeHash,
        DateTime expiresAt,
        CancellationToken ct = default)
    {
        await UpdateAsync(id, link => link.Resend(codeHash, expiresAt), ct);
    }

    public async Task SetPasswordAsync(
        Guid id,
        string passwordHash,
        CancellationToken ct = default)
    {
        await UpdateAsync(id, link => link.SetPassword(passwordHash), ct);
    }

    public async Task ClearPasswordAsync(
        Guid id,
        CancellationToken ct = default)
    {
        await UpdateAsync(id, link => link.ClearPassword(), ct);
    }

    /// <summary>
    /// Loads a link, applies a change and saves.
    /// </summary>
    /// <param name="id">Link id</param>
    /// <param name="change">Change to apply</param>
    private async Task UpdateAsync(
        Guid id,
        Action<AccountApp> change,
        CancellationToken ct)
    {
        await repository.UpdateAsync(
            id,
            change,
            ct);
    }
}
