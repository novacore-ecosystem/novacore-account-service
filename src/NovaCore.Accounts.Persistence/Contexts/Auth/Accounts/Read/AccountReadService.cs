using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.Accounts.Domain.Auth.Enums;
using NovaCore.Accounts.Persistence.Engine;
using NovaCore.BuildingBlock.Persistence;
using NovaCore.BuildingBlock.SharedKernel.Authorization;

namespace NovaCore.Accounts.Persistence.Contexts.Auth.Accounts.Read;

public sealed class AccountReadService(AccountsDbContext dbContext) : IAccountReadService, IPersistenceService
{
    public Task<Account?> FindByLoginAsync(
        string identifier,
        CancellationToken ct = default)
    {
        var query = dbContext.Accounts.AsNoTracking();

        return Email.IsValid(identifier)
            ? query.FirstOrDefaultAsync(x => x.Username == identifier || x.Email == Email.Create(identifier), ct)
            : query.FirstOrDefaultAsync(x => x.Username == identifier, ct);
    }

    public Task<Account?> FindByIdAsync(
        Guid id,
        CancellationToken ct = default)
        => dbContext.Accounts
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task<bool> ExistsAsync(
        string username,
        string email,
        CancellationToken ct = default)
    {
        var normalizedEmail = Email.Create(email.Trim().ToLowerInvariant());

        return dbContext.Accounts.AnyAsync(x => x.Username == username || x.Email == normalizedEmail, ct);
    }

    public async Task<string[]> GetEffectivePermissionsAsync(
        Guid accountId,
        CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;

        var directRoleIds = dbContext.Set<AccountRole>()
            .Where(x => x.AccountId == accountId)
            .Select(x => x.RoleId);

        var positionRoleIds = dbContext.Set<AccountPosition>()
            .Where(x => x.AccountId == accountId
                && x.Status == AccountPositionStatus.Active
                && (x.ExpiredAt == null || x.ExpiredAt > now))
            .Join(
                dbContext.Set<PositionRole>(),
                accountPosition => accountPosition.PositionId,
                positionRole => positionRole.PositionId,
                (_, positionRole) => positionRole.RoleId);

        var roleKeys = await directRoleIds
            .Union(positionRoleIds)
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
}
