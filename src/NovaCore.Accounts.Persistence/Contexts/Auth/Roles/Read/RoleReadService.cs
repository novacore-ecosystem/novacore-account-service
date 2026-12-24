using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Roles;
using NovaCore.Accounts.Application.Features.Auth.Roles.DTOs;
using NovaCore.BuildingBlock.SharedKernel.Authorization;

namespace NovaCore.Accounts.Persistence.Contexts.Auth.Roles.Read;

public sealed class RoleReadService(
    AccountsDbContext dbContext) : IRoleReadService, IPersistenceService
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

    public async Task<Guid[]> FindDefaultIdsAsync(
        CancellationToken ct = default)
    {
        return await dbContext.Roles
            .AsNoTracking()
            .Where(x => x.IsDefault)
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
        return await dbContext.Roles
            .AsNoTracking()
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

    public async Task<RoleDetailDto?> GetDetailAsync(
        Guid id,
        CancellationToken ct = default)
    {
        var role = await dbContext.Roles
            .AsNoTracking()
            .Include(x => x.Translations)
            .FirstOrDefaultAsync(x => x.Id == id, ct);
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
