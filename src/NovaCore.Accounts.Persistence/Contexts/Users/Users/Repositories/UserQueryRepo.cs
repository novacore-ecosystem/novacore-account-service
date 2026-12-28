using NovaCore.Accounts.Application.Abstractions.Persistence.Users;
using NovaCore.Accounts.Application.Features.Users.DTOs;
using NovaCore.Accounts.Domain.Users.Enums;
using NovaCore.Accounts.Persistence.Common;
using NovaCore.Accounts.Persistence.Contexts.Users.Users.Mapping;
using NovaCore.Accounts.Persistence.Contexts.Users.Users.Repositories.Extensions;

namespace NovaCore.Accounts.Persistence.Contexts.Users.Users.Repositories;

public sealed class UserQueryRepo(
    AccountsDbContext dbContext) : IUserQueryRepository, IPersistenceService
{
    public async Task<UserDetailDto?> GetDetailAsync(
        Guid id,
        CancellationToken ct = default)
    {
        var user = await dbContext
            .LiveUsersWithDetails()
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        return user?.ToDetail();
    }

    public async Task<UserDetailDto[]> GetDetailsAsync(
        Guid[] ids,
        CancellationToken ct = default)
    {
        var users = await dbContext
            .LiveUsersWithDetails()
            .Where(x => ids.Contains(x.Id))
            .ToListAsync(ct);

        return [.. users.Select(x => x.ToDetail())];
    }

    public async Task<UserStatsDto> GetStatsAsync(CancellationToken ct = default)
    {
        var counts = await dbContext.Users
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .GroupBy(x => x.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Status, x => x.Count, ct);

        return new UserStatsDto(
            counts.Values.Sum(),
            counts.GetValueOrDefault(UserStatus.Active),
            counts.GetValueOrDefault(UserStatus.Inactive),
            counts.GetValueOrDefault(UserStatus.Suspended),
            counts.GetValueOrDefault(UserStatus.Locked),
            counts.GetValueOrDefault(UserStatus.PendingVerification));
    }

    public async Task<UserSearchResult> SearchAsync(
        string? keyword,
        int skip,
        int take,
        CancellationToken ct = default)
    {
        var query = dbContext.Users
            .AsNoTracking()
            .Where(x => !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pattern = $"%{keyword}%";
            query = query.Where(x => EF.Functions.ILike(
                x.Username,
                pattern) || EF.Functions.ILike(x.DisplayName, pattern));
        }

        var total = await query.CountAsync(ct);
        var page = await query
            .OrderBy(x => x.Username)
            .Skip(skip)
            .Take(take)
            .ToListAsync(ct);
        var items = page
            .Select(x => new UserListItemDto(
                x.Id,
                x.Username,
                x.DisplayName,
                x.Status,
                null));

        return new UserSearchResult([.. items], total);
    }

    public async Task<UserSuggestionDto[]> SuggestAsync(
        string keyword,
        string[] roleCodes,
        int limit,
        CancellationToken ct = default)
    {
        var pattern = $"{LikePattern.Escape(keyword)}%";
        var query = dbContext.Users
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.Status == UserStatus.Active)
            .Where(x => EF.Functions.ILike(
                x.Username,
                pattern) || EF.Functions.ILike(x.DisplayName, pattern));

        if (roleCodes.Length > 0)
        {
            var userIds = await dbContext.FindUserIdsWithRolesAsync(roleCodes, ct);
            query = query.Where(x => userIds.Contains(x.Id));
        }

        var users = await query
            .OrderBy(x => x.DisplayName)
            .Take(limit)
            .Include(x => x.Avatar)
            .ToListAsync(ct);
        var items = users
            .Select(x => new UserSuggestionDto(
                x.Id,
                x.Username,
                x.DisplayName,
                x.Avatar?.MediaId));

        return [.. items];
    }
}
