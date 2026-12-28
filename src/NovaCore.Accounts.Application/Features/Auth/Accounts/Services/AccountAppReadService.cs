using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.Accounts.Domain.Auth.Accounts;
using NovaCore.Accounts.Domain.Auth.Enums;
using NovaCore.BuildingBlock.Application.Abstractions.Services;

namespace NovaCore.Accounts.Application.Features.Auth.Accounts.Services;

public sealed class AccountAppReadService(
    IAccountAppRepository repository) : IAccountAppReadService, IAppService
{
    public async Task<AccountApp?> FindAsync(
        Guid accountId,
        Guid appId,
        CancellationToken ct = default)
    {
        return await repository.GetAsync(
            x => x.AccountId == accountId && x.AppId == appId,
            ct);
    }

    public async Task<AccountApp[]> ListPendingAsync(
        Guid accountId,
        CancellationToken ct = default)
    {
        return await repository.ListAsync(
            x => x.AccountId == accountId
                && x.Status == AccountAppStatus.PendingVerification,
            ct);
    }
}
