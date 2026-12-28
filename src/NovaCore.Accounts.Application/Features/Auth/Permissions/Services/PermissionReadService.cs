using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Permissions;
using NovaCore.Accounts.Application.Features.Auth.Permissions.DTOs;
using NovaCore.Accounts.Application.Features.Auth.Roles.DTOs;
using NovaCore.BuildingBlock.Application.Abstractions.Services;

namespace NovaCore.Accounts.Application.Features.Auth.Permissions.Services;

public sealed class PermissionReadService(
    IPermissionQueryRepository repository) : IPermissionReadService, IAppService
{
    public async Task<PermissionDto[]> ListAsync(CancellationToken ct = default)
    {
        return await repository.ListAsync(ct);
    }

    public async Task<PermissionCatalogChange> GetCatalogAsync(CancellationToken ct = default)
    {
        return await repository.GetCatalogAsync(ct);
    }
}
