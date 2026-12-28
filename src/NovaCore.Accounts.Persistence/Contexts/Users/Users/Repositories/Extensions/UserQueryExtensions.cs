namespace NovaCore.Accounts.Persistence.Contexts.Users.Users.Repositories.Extensions;

internal static class UserQueryExtensions
{
    /// <summary>
    /// Live users with profile, avatar and contacts
    /// </summary>
    /// <param name="dbContext">Accounts context</param>
    /// <returns>A query of users</returns>
    public static IQueryable<User> LiveUsersWithDetails(this AccountsDbContext dbContext)
        => dbContext.Users
            .AsNoTracking()
            .Include(x => x.Profile)
            .Include(x => x.Avatar)
            .Include(x => x.Contacts)
            .Where(x => !x.IsDeleted);

    /// <summary>
    /// Ids of accounts holding at least one of the roles
    /// </summary>
    /// <param name="dbContext">Accounts context</param>
    /// <param name="roleCodes">Role codes</param>
    /// <returns>The account ids</returns>
    public static async Task<Guid[]> FindUserIdsWithRolesAsync(
        this AccountsDbContext dbContext,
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
}
