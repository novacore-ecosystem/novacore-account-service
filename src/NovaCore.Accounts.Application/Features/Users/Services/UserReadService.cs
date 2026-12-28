using NovaCore.Accounts.Application.Abstractions.Persistence.Users;
using NovaCore.Accounts.Application.Features.Users.DTOs;
using NovaCore.BuildingBlock.Application.Abstractions.Services;

namespace NovaCore.Accounts.Application.Features.Users.Services;

public sealed class UserReadService(
    IUserQueryRepository repository) : IUserReadService, IAppService
{
    public async Task<UserDetailDto?> GetDetailAsync(
        Guid id,
        CancellationToken ct = default)
    {
        return await repository.GetDetailAsync(id, ct);
    }

    public async Task<UserDetailDto[]> GetDetailsAsync(
        Guid[] ids,
        CancellationToken ct = default)
    {
        return await repository.GetDetailsAsync(ids, ct);
    }

    public async Task<UserSearchResult> SearchAsync(
        string? keyword,
        int skip,
        int take,
        CancellationToken ct = default)
    {
        return await repository.SearchAsync(keyword, skip, take, ct);
    }

    public async Task<UserStatsDto> GetStatsAsync(CancellationToken ct = default)
    {
        return await repository.GetStatsAsync(ct);
    }

    public async Task<UserSuggestionDto[]> SuggestAsync(
        string keyword,
        string[] roleCodes,
        int limit,
        CancellationToken ct = default)
    {
        return await repository.SuggestAsync(keyword, roleCodes, limit, ct);
    }
}
