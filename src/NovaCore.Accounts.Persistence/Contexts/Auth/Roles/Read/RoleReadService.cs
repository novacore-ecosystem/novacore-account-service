using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Roles;
using NovaCore.Accounts.Persistence.Engine;
using NovaCore.BuildingBlock.Persistence;

namespace NovaCore.Accounts.Persistence.Contexts.Auth.Roles.Read;

public sealed class RoleReadService(AccountsDbContext dbContext) : IRoleReadService, IPersistenceService
{
    public async Task<Guid?> FindIdByCodeAsync(
        string code,
        CancellationToken ct = default)
    {
        var roleCode = RoleCode.Create(code);

        return await dbContext.Roles
            .AsNoTracking()
            .Where(x => x.Code == roleCode)
            .Select(x => (Guid?)x.Id)
            .FirstOrDefaultAsync(ct);
    }
}
