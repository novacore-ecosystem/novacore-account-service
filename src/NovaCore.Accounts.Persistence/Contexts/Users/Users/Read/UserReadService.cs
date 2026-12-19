using NovaCore.Accounts.Application.Abstractions.Persistence.Users;
using NovaCore.Accounts.Application.Features.Users.DTOs;
using NovaCore.Accounts.Domain.Users.Enums;

namespace NovaCore.Accounts.Persistence.Contexts.Users.Users.Read;

public sealed class UserReadService(
    AccountsDbContext dbContext) : IUserReadService, IPersistenceService
{
    public async Task<UserDetailDto?> GetDetailAsync(
        Guid id,
        CancellationToken ct = default)
    {
        var user = await dbContext.Users
            .AsNoTracking()
            .Include(x => x.Profile)
            .Include(x => x.Avatar)
            .Include(x => x.Contacts)
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, ct);

        return user is null ? null : ToDetail(user);
    }

    public async Task<UserDetailDto[]> GetDetailsAsync(
        Guid[] ids,
        CancellationToken ct = default)
    {
        var users = await dbContext.Users
            .AsNoTracking()
            .Include(x => x.Profile)
            .Include(x => x.Avatar)
            .Include(x => x.Contacts)
            .Where(x => ids.Contains(x.Id) && !x.IsDeleted)
            .ToListAsync(ct);

        return [.. users.Select(ToDetail)];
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
        var pattern = $"{EscapeLike(keyword)}%";
        var query = dbContext.Users
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.Status == UserStatus.Active)
            .Where(x => EF.Functions.ILike(
                x.Username,
                pattern) || EF.Functions.ILike(x.DisplayName, pattern));

        if (roleCodes.Length > 0)
        {
            var userIds = await FindUserIdsWithRolesAsync(roleCodes, ct);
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

    /// <summary>
    /// Finds ids of accounts holding at least one of the roles
    /// </summary>
    /// <param name="roleCodes">Role codes</param>
    /// <returns>The account ids</returns>
    private async Task<Guid[]> FindUserIdsWithRolesAsync(
        string[] roleCodes,
        CancellationToken ct)
    {
        var wanted = roleCodes
            .Select(x => x.Trim().ToLowerInvariant())
            .ToArray();
        var roles = await dbContext.Roles
            .AsNoTracking()
            .Select(x => new { x.Id, x.Code })
            .ToListAsync(ct);
        var roleIds = roles
            .Where(x => wanted.Contains(x.Code.Value))
            .Select(x => x.Id)
            .ToArray();

        return await dbContext
            .Set<AccountRole>()
            .AsNoTracking()
            .Where(x => roleIds.Contains(x.RoleId))
            .Select(x => x.AccountId)
            .Distinct()
            .ToArrayAsync(ct);
    }

    /// <summary>
    /// Escapes the characters that act as wildcards in a LIKE pattern
    /// </summary>
    /// <param name="text">Text to match literally</param>
    /// <returns>The escaped text</returns>
    private static string EscapeLike(string text)
        => text
            .Replace("\\", "\\\\")
            .Replace("%", "\\%")
            .Replace("_", "\\_");

    /// <summary>
    /// Picks the main phone, or the first one
    /// </summary>
    /// <param name="user">User with contacts loaded</param>
    /// <returns>The number, or null when none</returns>
    private static string? PrimaryPhone(User user) => user.Contacts
        .Where(x => x.ContactType == ContactType.Phone)
        .OrderByDescending(x => x.IsPrimary)
        .FirstOrDefault()?.Value;

    /// <summary>
    /// Maps a user with its profile to a detail
    /// </summary>
    /// <param name="user">User with profile loaded</param>
    /// <returns>The detail</returns>
    private static UserDetailDto ToDetail(User user)
    {
        var profile = user.Profile;

        return new UserDetailDto(
            user.Id,
            user.Username,
            user.DisplayName,
            user.Status,
            user.UserType,
            profile?.PersonalName.FirstName,
            profile?.PersonalName.MiddleName,
            profile?.PersonalName.LastName,
            profile?.Birthday,
            profile?.Gender,
            profile?.Biography,
            profile?.Occupation,
            profile?.Company,
            profile?.Website,
            profile?.Language?.Value,
            profile?.TimeZone,
            profile?.CountryCode,
            PrimaryPhone(user),
            user.IsProfileCompleted,
            user.Avatar?.MediaId);
    }
}
