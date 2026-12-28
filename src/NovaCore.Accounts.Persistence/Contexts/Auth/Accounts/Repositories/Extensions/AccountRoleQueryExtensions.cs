namespace NovaCore.Accounts.Persistence.Contexts.Auth.Accounts.Repositories.Extensions;

internal static class AccountRoleQueryExtensions
{
    /// <summary>
    /// Selects the roles an account holds
    /// </summary>
    /// <param name="dbContext">Accounts context</param>
    /// <param name="accountId">Account id</param>
    /// <returns>A query of role ids</returns>
    public static IQueryable<Guid> RoleIdsOf(
        this AccountsDbContext dbContext,
        Guid accountId)
        => dbContext
            .Set<AccountRole>()
            .Where(x => x.AccountId == accountId)
            .Select(x => x.RoleId);
    /// <summary>
    /// Selects the roles of an account that belong to one app
    /// </summary>
    /// <param name="dbContext">Accounts context</param>
    /// <param name="accountId">Account id</param>
    /// <param name="appId">App id, null for the platform</param>
    /// <returns>A query of role ids</returns>
    public static IQueryable<Guid> RoleIdsOf(
        this AccountsDbContext dbContext,
        Guid accountId,
        Guid? appId)
        => dbContext
            .Set<AccountRole>()
            .Where(x => x.AccountId == accountId)
            .Join(
                dbContext.Roles.Where(r => r.AppId == appId),
                accountRole => accountRole.RoleId,
                role => role.Id,
                (accountRole, _) => accountRole.RoleId);
}
