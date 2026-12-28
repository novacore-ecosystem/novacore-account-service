using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.Accounts.Domain.Auth.Accounts;
using NovaCore.BuildingBlock.Application.Abstractions.Services;

namespace NovaCore.Accounts.Application.Features.Auth.Accounts.Services;

public sealed class AccountAppWriteService(
    IAccountAppRepository repository) : IAccountAppWriteService, IAppService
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
        CancellationToken ct = default)
    {
        var confirmed = false;

        await repository.UpdateAsync(
            id,
            link => confirmed = link.TryConfirm(codeHash),
            ct);

        return confirmed;
    }

    public async Task ResendCodeAsync(
        Guid id,
        string codeHash,
        DateTime expiresAt,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            link => link.Resend(codeHash, expiresAt),
            ct);
    }

    public async Task SetPasswordAsync(
        Guid id,
        string passwordHash,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            link => link.SetPassword(passwordHash),
            ct);
    }

    public async Task ClearPasswordAsync(
        Guid id,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            link => link.ClearPassword(),
            ct);
    }

    public async Task<bool> AcceptInvitationAsync(
        Guid id,
        string codeHash,
        string? passwordHash,
        CancellationToken ct = default)
    {
        var accepted = false;

        await repository.UpdateAsync(
            id,
            link => accepted = link.TryAccept(codeHash, passwordHash),
            ct);

        return accepted;
    }
}
