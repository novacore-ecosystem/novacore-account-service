using NovaCore.Accounts.Application.Abstractions.Persistence.Members;
using NovaCore.Accounts.Application.Features.Members.DTOs;
using NovaCore.BuildingBlock.Application.Abstractions.Services;

namespace NovaCore.Accounts.Application.Features.Members.Services;

public sealed class MemberReadService(
    IMemberQueryRepository repository) : IMemberReadService, IAppService
{
    public async Task<MemberPageDto> SearchAsync(
        string? search,
        MemberStatus? status,
        Guid? roleId,
        int pageNumber,
        int pageSize,
        CancellationToken ct = default)
    {
        return await repository.SearchAsync(
            search,
            status,
            roleId,
            pageNumber,
            pageSize,
            ct);
    }

    public async Task<MemberDto?> GetAsync(
        Guid id,
        CancellationToken ct = default)
    {
        return await repository.GetAsync(id, ct);
    }

    public async Task<MemberStatsDto> GetStatsAsync(CancellationToken ct = default)
    {
        return await repository.GetStatsAsync(ct);
    }
}
