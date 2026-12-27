using NovaCore.Accounts.Application.Features.Auth.Invitations.DTOs;
using NovaCore.Accounts.Domain.Users;
using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.Accounts.Application.Features.Auth.Accounts.DTOs;
using NovaCore.Accounts.Domain.Auth.Enums;
using NovaCore.BuildingBlock.SharedKernel.Authorization;

namespace NovaCore.Accounts.Persistence.Contexts.Auth.Accounts.Read;

public sealed class AccountReadService(
    AccountsDbContext dbContext) : IAccountReadService, IPersistenceService
{
    public async Task<Account?> FindByLoginAsync(
        string identifier,
        CancellationToken ct = default)
    {
        var query = dbContext.Accounts.AsNoTracking();

        return Email.IsValid(identifier)
            ? await query.FirstOrDefaultAsync(
                x => x.Username == identifier || x.Email == Email.Create(identifier),
                ct)
            : await query.FirstOrDefaultAsync(
                x => x.Username == identifier,
                ct);
    }

    public async Task<Account?> FindByIdAsync(
        Guid id,
        CancellationToken ct = default)
    {
        return await dbContext.Accounts
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task<bool> ExistsAsync(
        string username,
        string email,
        CancellationToken ct = default)
    {
        var normalizedEmail = Email.Create(email.Trim().ToLowerInvariant());

        return await dbContext.Accounts.AnyAsync(
            x => x.Username == username || x.Email == normalizedEmail,
            ct);
    }

    public async Task<bool> IsUsernameTakenAsync(
        string username,
        Guid exceptAccountId,
        CancellationToken ct = default)
    {
        return await dbContext.Accounts.AnyAsync(
            x => x.Username == username && x.Id != exceptAccountId,
            ct);
    }

    public async Task<string[]> GetEffectivePermissionsAsync(
        Guid accountId,
        Guid? appId,
        CancellationToken ct = default)
    {
        var roleKeys = await GetRoleIds(accountId, appId)
            .Select(x => x.ToString())
            .ToListAsync(ct);

        var accountKey = accountId.ToString();

        var keys = await dbContext.PermissionGrants
            .Where(g => (g.ProviderName == PermissionProviderName.Role && roleKeys.Contains(g.ProviderKey))
                || (g.ProviderName == PermissionProviderName.User && g.ProviderKey == accountKey))
            .Join(
                dbContext.PermissionDefinitions.Where(d => d.Status == PermissionDefinitionStatus.Active),
                grant => grant.PermissionDefinitionId,
                definition => definition.Id,
                (_, definition) => definition.Key)
            .ToListAsync(ct);

        return [.. keys.Select(x => x.Value).Distinct()];
    }

    public async Task<int> GetAuthVersionAsync(
        Guid accountId,
        CancellationToken ct = default)
    {
        return await dbContext.Accounts
            .AsNoTracking()
            .Where(x => x.Id == accountId)
            .Select(x => x.AuthVersion)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<Guid?> FindIdByEmailAsync(
        string email,
        CancellationToken ct = default)
    {
        if (!Email.IsValid(email.Trim())) return null;

        var normalized = Email.Create(email.Trim().ToLowerInvariant());

        return await dbContext.Accounts
            .AsNoTracking()
            .Where(x => x.Email == normalized)
            .Select(x => (Guid?)x.Id)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<string[]> GetRoleCodesAsync(
        Guid accountId,
        CancellationToken ct = default)
    {
        var codes = await dbContext.Roles
            .AsNoTracking()
            .Where(x => GetRoleIds(accountId).Contains(x.Id))
            .Select(x => x.Code)
            .ToListAsync(ct);

        return [.. codes.Select(x => x.Value).Order()];
    }

    public async Task<RoleRefDto[]> GetRolesAsync(
        Guid accountId,
        CancellationToken ct = default)
    {
        var roles = await dbContext.Roles
            .AsNoTracking()
            .Where(x => GetRoleIds(accountId).Contains(x.Id))
            .Select(x => new { x.Id, x.Code, x.Name })
            .ToListAsync(ct);

        return [.. roles
            .Select(x => new RoleRefDto(
                x.Id,
                x.Code.Value,
                x.Name))
            .OrderBy(x => x.Code)];
    }

    public async Task<AppAdminDto[]> GetRoleMembersAsync(
        Guid roleId,
        CancellationToken ct = default)
    {
        var accountIds = dbContext
            .Set<AccountRole>()
            .Where(x => x.RoleId == roleId)
            .Select(x => x.AccountId);
        var accounts = await dbContext.Accounts
            .AsNoTracking()
            .Where(x => accountIds.Contains(x.Id))
            .Select(x => new { x.Id, x.Email, x.Status })
            .ToListAsync(ct);
        var names = await dbContext
            .Set<User>()
            .AsNoTracking()
            .Where(x => accountIds.Contains(x.Id))
            .ToDictionaryAsync(
                x => x.Id,
                x => x.DisplayName,
                ct);

        return [.. accounts
            .Select(x => new AppAdminDto(
                x.Id,
                x.Email.Value,
                names.GetValueOrDefault(x.Id, string.Empty),
                x.Status))
            .OrderBy(x => x.Email)];
    }

    public async Task<Dictionary<Guid, string>> GetEmailsAsync(
        Guid[] ids,
        CancellationToken ct = default)
    {
        var items = await dbContext.Accounts
            .AsNoTracking()
            .Where(x => ids.Contains(x.Id))
            .Select(x => new { x.Id, x.Email })
            .ToListAsync(ct);

        return items.ToDictionary(x => x.Id, x => x.Email.Value);
    }

    /// <summary>
    /// Selects the roles an account holds
    /// </summary>
    /// <param name="accountId">Account id</param>
    /// <returns>A query of role ids</returns>
    private IQueryable<Guid> GetRoleIds(Guid accountId)
    {
        return dbContext
            .Set<AccountRole>()
            .Where(x => x.AccountId == accountId)
            .Select(x => x.RoleId);
    }

    /// <summary>
    /// Selects the roles of an account that belong to one app
    /// </summary>
    /// <param name="accountId">Account id</param>
    /// <param name="appId">App id, null for the platform</param>
    /// <returns>A query of role ids</returns>
    private IQueryable<Guid> GetRoleIds(
        Guid accountId,
        Guid? appId)
    {
        return dbContext
            .Set<AccountRole>()
            .Where(x => x.AccountId == accountId)
            .Join(
                dbContext.Roles.Where(r => r.AppId == appId),
                accountRole => accountRole.RoleId,
                role => role.Id,
                (accountRole, _) => accountRole.RoleId);
    }
}
