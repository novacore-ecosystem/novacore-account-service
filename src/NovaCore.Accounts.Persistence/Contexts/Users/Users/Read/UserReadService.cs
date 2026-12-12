using NovaCore.Accounts.Application.Abstractions.Persistence.Users;
using NovaCore.Accounts.Application.Features.Users.DTOs;
using NovaCore.Accounts.Domain.Users.Enums;
using NovaCore.Accounts.Persistence.Engine;
using NovaCore.BuildingBlock.Persistence;

namespace NovaCore.Accounts.Persistence.Contexts.Users.Users.Read;

public sealed class UserReadService(AccountsDbContext dbContext) : IUserReadService, IPersistenceService
{
    public async Task<UserDetailDto?> GetDetailAsync(
        Guid id,
        CancellationToken ct = default)
    {
        var user = await dbContext.Users
            .AsNoTracking()
            .Include(x => x.Profile)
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
            .Include(x => x.Contacts)
            .Where(x => ids.Contains(x.Id) && !x.IsDeleted)
            .ToListAsync(ct);

        return [.. users.Select(ToDetail)];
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
            query = query.Where(x => EF.Functions.ILike(x.Username, pattern) || EF.Functions.ILike(x.DisplayName, pattern));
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

    /// <summary>
    /// Picks the main phone, or the first one.
    /// </summary>
    /// <param name="user">User with contacts loaded</param>
    /// <returns>The number, or null when none</returns>
    private static string? PrimaryPhone(User user) => user.Contacts
        .Where(x => x.ContactType == ContactType.Phone)
        .OrderByDescending(x => x.IsPrimary)
        .FirstOrDefault()?.Value;

    /// <summary>
    /// Maps a user with its profile to a detail.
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
            user.IsProfileCompleted);
    }
}
