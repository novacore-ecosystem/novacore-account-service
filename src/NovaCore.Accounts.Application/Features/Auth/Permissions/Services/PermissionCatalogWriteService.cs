using NovaCore.Accounts.Domain.Auth.ValueObjects;
using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Permissions;
using NovaCore.Accounts.Application.Features.Auth.Permissions.DTOs;
using NovaCore.Accounts.Domain.Auth.Enums;
using NovaCore.Accounts.Domain.Auth.Permissions;
using NovaCore.BuildingBlock.Application.Abstractions.Services;
using NovaCore.BuildingBlock.SharedKernel.Authorization;

namespace NovaCore.Accounts.Application.Features.Auth.Permissions.Services;

public sealed class PermissionCatalogWriteService(
    IPermissionDefinitionRepository definitionRepository,
    IPermissionGroupRepository groupRepository,
    IPermissionGrantRepository grantRepository,
    OperatorRoleGrants operatorRoleGrants,
    IUnitOfWork unitOfWork) : IPermissionCatalogWriteService, IAppService
{
    public async Task<PermissionCatalogResult> ApplyAsync(
        PermissionCatalogChange change,
        CancellationToken ct = default)
    {
        var groups = await EnsureGroupsAsync(
            change.Present.Select(x => x.Group),
            ct);
        var existing = (await definitionRepository.ListAsync(x => true, ct)).ToDictionary(x => x.Key.Value);

        var created = 0;
        var activated = 0;

        foreach (var entry in change.Present)
        {
            if (existing.TryGetValue(entry.Key, out var definition))
            {
                if (definition.Status != PermissionDefinitionStatus.Deprecated) continue;

                await definitionRepository.UpdateAsync(
                    definition.Id,
                    x => x.Activate(),
                    ct);
                activated++;
                continue;
            }

            var added = PermissionDefinition.Create(
                PermissionKey.Create(entry.Key),
                groups[entry.Group],
                ToProviders(entry.Providers),
                isSystemPermission: true);
            await definitionRepository.AddAsync(added, ct);
            created++;
        }

        var (deprecated, deleted) = await DropAsync(
            change.Removed,
            existing,
            ct);

        await unitOfWork.SaveChangesAsync(ct);
        await operatorRoleGrants.SyncAsync(ct);

        return new PermissionCatalogResult(
            created,
            activated,
            deprecated,
            deleted);
    }

    /// <summary>
    /// Creates the missing groups
    /// </summary>
    /// <param name="codes">Group codes</param>
    /// <returns>Group ids by code</returns>
    private async Task<Dictionary<string, Guid>> EnsureGroupsAsync(
        IEnumerable<string> codes,
        CancellationToken ct)
    {
        var existing = (await groupRepository.ListAsync(x => true, ct)).ToDictionary(
            x => x.Code.Value,
            x => x.Id);
        var order = existing.Count;

        var missingCodes = codes
            .Distinct()
            .Where(x => !existing.ContainsKey(x));
        foreach (var code in missingCodes)
        {
            var group = PermissionGroup.Create(
                PermissionGroupCode.Create(code),
                order++);
            await groupRepository.AddAsync(group, ct);
            existing[code] = group.Id;
        }

        return existing;
    }

    /// <summary>
    /// Deprecates dropped keys that are still held and deletes the others
    /// </summary>
    /// <param name="removedKeys">Keys that were dropped</param>
    /// <param name="existing">Definitions by key</param>
    /// <returns>Number deprecated and number deleted</returns>
    private async Task<(int Deprecated, int Deleted)> DropAsync(
        string[] removedKeys,
        Dictionary<string, PermissionDefinition> existing,
        CancellationToken ct)
    {
        var deprecated = 0;
        var deleted = 0;

        foreach (var key in removedKeys)
        {
            if (!existing.TryGetValue(key, out var definition)) continue;

            if (await grantRepository.ExistsAsync(x => x.PermissionDefinitionId == definition.Id, ct))
            {
                if (definition.Status == PermissionDefinitionStatus.Deprecated) continue;

                await definitionRepository.UpdateAsync(
                    definition.Id,
                    x => x.Deprecate(),
                    ct);
                deprecated++;
            }
            else
            {
                await definitionRepository.RemoveRangeAsync(x => x.Id == definition.Id, ct);
                deleted++;
            }
        }

        return (deprecated, deleted);
    }

    /// <summary>
    /// Converts provider names to flags
    /// </summary>
    /// <param name="providers">Provider names</param>
    /// <returns>The combined flags</returns>
    private static PermissionProviderName ToProviders(string[] providers)
        => providers.Aggregate(
            PermissionProviderName.None,
            (flags, name) => flags | Enum.Parse<PermissionProviderName>(
                name,
                ignoreCase: true));
}
