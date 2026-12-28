using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.Accounts.Application.Features.Auth.Accounts.DTOs;
using NovaCore.Accounts.Application.Features.Auth.Invitations.DTOs;
using NovaCore.Accounts.Domain.Auth.Accounts;
using NovaCore.BuildingBlock.Application.Abstractions.Services;

namespace NovaCore.Accounts.Application.Features.Auth.Accounts.Services;

public sealed class AccountReadService(
    IAccountQueryRepository repository) : IAccountReadService, IAppService
{
    public async Task<Account?> FindByLoginAsync(
        string identifier,
        CancellationToken ct = default)
    {
        return await repository.FindByLoginAsync(identifier, ct);
    }

    public async Task<Account?> FindByIdAsync(
        Guid id,
        CancellationToken ct = default)
    {
        return await repository.FindByIdAsync(id, ct);
    }

    public async Task<bool> ExistsAsync(
        string username,
        string email,
        CancellationToken ct = default)
    {
        return await repository.ExistsAsync(username, email, ct);
    }

    public async Task<bool> IsUsernameTakenAsync(
        string username,
        Guid exceptAccountId,
        CancellationToken ct = default)
    {
        return await repository.IsUsernameTakenAsync(
            username,
            exceptAccountId,
            ct);
    }

    public async Task<string[]> GetEffectivePermissionsAsync(
        Guid accountId,
        Guid? appId,
        CancellationToken ct = default)
    {
        return await repository.GetEffectivePermissionsAsync(
            accountId,
            appId,
            ct);
    }

    public async Task<int> GetAuthVersionAsync(
        Guid accountId,
        CancellationToken ct = default)
    {
        return await repository.GetAuthVersionAsync(accountId, ct);
    }

    public async Task<Guid?> FindIdByEmailAsync(
        string email,
        CancellationToken ct = default)
    {
        return await repository.FindIdByEmailAsync(email, ct);
    }

    public async Task<string[]> GetRoleCodesAsync(
        Guid accountId,
        CancellationToken ct = default)
    {
        return await repository.GetRoleCodesAsync(accountId, ct);
    }

    public async Task<Dictionary<Guid, string>> GetEmailsAsync(
        Guid[] ids,
        CancellationToken ct = default)
    {
        return await repository.GetEmailsAsync(ids, ct);
    }

    public async Task<RoleRefDto[]> GetRolesAsync(
        Guid accountId,
        CancellationToken ct = default)
    {
        return await repository.GetRolesAsync(accountId, ct);
    }

    public async Task<AppAdminDto[]> GetRoleMembersAsync(
        Guid roleId,
        CancellationToken ct = default)
    {
        return await repository.GetRoleMembersAsync(roleId, ct);
    }
}
