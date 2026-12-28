using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Roles;
using NovaCore.Accounts.Application.Abstractions.Settings;
using NovaCore.Accounts.Application.Features.Auth.Roles.DTOs;
using NovaCore.BuildingBlock.SharedKernel.Authorization;

namespace NovaCore.Accounts.Persistence.Contexts.Auth.Roles.Repositories;

public sealed class RoleQueryRepo(
    AccountsDbContext dbContext,
    ICurrentApp currentApp) : IRoleQueryRepository, IPersistenceService
{
    public async Task<Guid[]> GetAppIdsAsync(
        IReadOnlyCollection<Guid> roleIds,
        CancellationToken ct = default)
    {
        return await dbContext.Roles
            .AsNoTracking()
            .Where(x => roleIds.Contains(x.Id) && x.AppId != null)
            .Select(x => x.AppId!.Value)
            .Distinct()
            .ToArrayAsync(ct);
    }

    public async Task<Guid?> FindIdByCodeAsync(
        string code,
        CancellationToken ct = default)
    {
        var roleCode = RoleCode.Create(code);
        var appId = await currentApp.GetAppIdAsync(ct);

        return await dbContext.Roles
            .AsNoTracking()
            .Where(x => x.AppId == appId && x.Code == roleCode)
            .Select(x => (Guid?)x.Id)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<Guid?> FindIdByCodeAsync(
        Guid appId,
        string code,
        CancellationToken ct = default)
    {
        var roleCode = RoleCode.Create(code);

        return await dbContext.Roles
            .AsNoTracking()
            .Where(x => x.AppId == appId && x.Code == roleCode)
            .Select(x => (Guid?)x.Id)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<Guid[]> FindDefaultIdsAsync(
        CancellationToken ct = default)
    {
        var appId = await currentApp.GetAppIdAsync(ct);

        return await dbContext.Roles
            .AsNoTracking()
            .Where(x => x.AppId == appId && x.IsDefault)
            .Select(x => x.Id)
            .ToArrayAsync(ct);
    }

    public async Task<Guid[]> FindAppDefaultIdsAsync(
        Guid appId,
        CancellationToken ct = default)
    {
        return await dbContext.AppRegistrationRoles
            .AsNoTracking()
            .Where(x => x.AppId == appId)
            .Select(x => x.RoleId)
            .ToArrayAsync(ct);
    }

    public async Task<RoleDto[]> ListAsync(CancellationToken ct = default)
    {
        var appId = await currentApp.GetAppIdAsync(ct);

        return await dbContext.Roles
            .AsNoTracking()
            .Where(x => x.AppId == appId)
            .OrderBy(x => x.Name)
            .Select(x => new RoleDto(
                x.Id,
                x.Code.Value,
                x.Name,
                x.Description,
                x.IsStatic,
                x.IsDefault))
            .ToArrayAsync(ct);
    }

    public async Task<RoleRowPageDto> SearchRowsAsync(
        string? search,
        int pageNumber,
        int pageSize,
        CancellationToken ct = default)
    {
        var appId = await currentApp.GetAppIdAsync(ct);
        var query = dbContext.Roles
            .AsNoTracking()
            .Where(x => x.AppId == appId);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = $"%{search}%";
            query = query.Where(x => EF.Functions.ILike(x.Name, pattern));
        }

        var total = await query.CountAsync(ct);
        var page = await query
            .OrderBy(x => x.Name)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new { x.Id, x.Name, x.Description, x.IsStatic })
            .ToListAsync(ct);

        var ids = page.Select(x => x.Id).ToArray();
        var keys = ids.Select(x => x.ToString()).ToArray();
        var permissionCounts = await dbContext.PermissionGrants
            .Where(g => g.ProviderName == PermissionProviderName.Role && keys.Contains(g.ProviderKey))
            .GroupBy(g => g.ProviderKey)
            .Select(g => new { Key = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.Count, ct);
        var memberCounts = await dbContext.Accounts
            .AsNoTracking()
            .SelectMany(x => x.Roles)
            .Where(r => ids.Contains(r.RoleId))
            .GroupBy(r => r.RoleId)
            .Select(g => new { Id = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Id, x => x.Count, ct);

        var items = page.Select(x => new RoleRowDto(
            x.Id,
            x.Name,
            x.Description,
            x.IsStatic,
            permissionCounts.GetValueOrDefault(x.Id.ToString()),
            memberCounts.GetValueOrDefault(x.Id)));

        return new RoleRowPageDto([.. items], total, pageNumber, pageSize);
    }

    public async Task<RoleDetailDto?> GetDetailAsync(
        Guid id,
        CancellationToken ct = default)
    {
        var appId = await currentApp.GetAppIdAsync(ct);
        var role = await dbContext.Roles
            .AsNoTracking()
            .Include(x => x.Translations)
            .FirstOrDefaultAsync(x => x.Id == id && x.AppId == appId, ct);
        if (role is null) return null;

        var roleKey = id.ToString();
        var permissions = await dbContext.PermissionGrants
            .Where(g => g.ProviderName == PermissionProviderName.Role && g.ProviderKey == roleKey)
            .Join(
                dbContext.PermissionDefinitions,
                grant => grant.PermissionDefinitionId,
                definition => definition.Id,
                (_, definition) => definition.Key)
            .ToListAsync(ct);

        return new RoleDetailDto(
            role.Id,
            role.Code.Value,
            role.Name,
            role.Description,
            role.IsStatic,
            role.IsDefault,
            [.. permissions.Select(x => x.Value).Order()],
            [.. role.Translations
                .OrderBy(x => x.LanguageCode.Value)
                .Select(x => new RoleTranslationDto(
                    x.LanguageCode.Value,
                    x.DisplayName,
                    x.Description))]);
    }
}
