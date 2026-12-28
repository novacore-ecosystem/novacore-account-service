using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Roles;
using NovaCore.Accounts.Application.Features.Auth.Roles.DTOs;
using NovaCore.BuildingBlock.Application.Abstractions.Services;

namespace NovaCore.Accounts.Application.Features.Auth.Roles.Services;

public sealed class RoleReadService(
    IRoleQueryRepository repository) : IRoleReadService, IAppService
{
    public async Task<Guid?> FindIdByCodeAsync(
        string code,
        CancellationToken ct = default)
    {
        return await repository.FindIdByCodeAsync(code, ct);
    }

    public async Task<Guid?> FindIdByCodeAsync(
        Guid appId,
        string code,
        CancellationToken ct = default)
    {
        return await repository.FindIdByCodeAsync(appId, code, ct);
    }

    public async Task<Guid[]> GetAppIdsAsync(
        IReadOnlyCollection<Guid> roleIds,
        CancellationToken ct = default)
    {
        return await repository.GetAppIdsAsync(roleIds, ct);
    }

    public async Task<Guid[]> FindDefaultIdsAsync(CancellationToken ct = default)
    {
        return await repository.FindDefaultIdsAsync(ct);
    }

    public async Task<Guid[]> FindAppDefaultIdsAsync(
        Guid appId,
        CancellationToken ct = default)
    {
        return await repository.FindAppDefaultIdsAsync(appId, ct);
    }

    public async Task<RoleDto[]> ListAsync(CancellationToken ct = default)
    {
        return await repository.ListAsync(ct);
    }

    public async Task<RoleRowPageDto> SearchRowsAsync(
        string? search,
        int pageNumber,
        int pageSize,
        CancellationToken ct = default)
    {
        return await repository.SearchRowsAsync(
            search,
            pageNumber,
            pageSize,
            ct);
    }

    public async Task<RoleDetailDto?> GetDetailAsync(
        Guid id,
        CancellationToken ct = default)
    {
        return await repository.GetDetailAsync(id, ct);
    }
}
