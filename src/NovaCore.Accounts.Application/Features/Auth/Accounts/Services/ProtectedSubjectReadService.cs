using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.BuildingBlock.Application.Abstractions.Services;

namespace NovaCore.Accounts.Application.Features.Auth.Accounts.Services;

public sealed class ProtectedSubjectReadService(
    IProtectedSubjectQueryRepository repository) : IProtectedSubjectReadService, IAppService
{
    public async Task<Guid[]> GetRootAccountIdsAsync(CancellationToken ct = default)
    {
        return await repository.GetRootAccountIdsAsync(ct);
    }

    public async Task<Guid[]> GetStaticRoleIdsAsync(CancellationToken ct = default)
    {
        return await repository.GetStaticRoleIdsAsync(ct);
    }

    public async Task<bool> IsSystemAdminRoleAsync(
        Guid roleId,
        CancellationToken ct = default)
    {
        return await repository.IsSystemAdminRoleAsync(roleId, ct);
    }

    public async Task<bool> HoldsSystemAdminAsync(
        Guid accountId,
        CancellationToken ct = default)
    {
        return await repository.HoldsSystemAdminAsync(accountId, ct);
    }
}
