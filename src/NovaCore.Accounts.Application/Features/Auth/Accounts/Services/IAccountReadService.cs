using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.Accounts.Application.Features.Auth.Accounts.DTOs;
using NovaCore.Accounts.Application.Features.Auth.Invitations.DTOs;
using NovaCore.Accounts.Domain.Auth.Accounts;
using NovaCore.BuildingBlock.Application.Abstractions.Services;

namespace NovaCore.Accounts.Application.Features.Auth.Accounts.Services;

public interface IAccountReadService
{
    /// <summary>
    /// Finds an account by sign-in name or email
    /// </summary>
    /// <param name="identifier">Normalized name or email</param>
    /// <returns>The account, or null</returns>
    Task<Account?> FindByLoginAsync(
        string identifier,
        CancellationToken ct = default);

    /// <summary>
    /// Finds an account by id
    /// </summary>
    /// <param name="id">Account id</param>
    /// <returns>The account, or null</returns>
    Task<Account?> FindByIdAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Whether a sign-in name or email is taken
    /// </summary>
    /// <param name="username">Normalized sign-in name</param>
    /// <param name="email">Email</param>
    /// <returns>True when taken</returns>
    Task<bool> ExistsAsync(
        string username,
        string email,
        CancellationToken ct = default);

    /// <summary>
    /// Whether another account uses a sign-in name
    /// </summary>
    /// <param name="username">Normalized sign-in name</param>
    /// <param name="exceptAccountId">Account to leave out</param>
    /// <returns>True when taken</returns>
    Task<bool> IsUsernameTakenAsync(
        string username,
        Guid exceptAccountId,
        CancellationToken ct = default);

    /// <summary>
    /// Resolves the permissions an account holds through its roles
    /// </summary>
    /// <param name="accountId">Account id</param>
    /// <param name="appId">App whose roles count, null for the platform</param>
    /// <returns>Distinct permission keys</returns>
    Task<string[]> GetEffectivePermissionsAsync(
        Guid accountId,
        Guid? appId,
        CancellationToken ct = default);

    /// <summary>
    /// Reads the current auth version of an account
    /// </summary>
    /// <param name="accountId">Account id</param>
    /// <returns>The version, or 0 when the account does not exist</returns>
    Task<int> GetAuthVersionAsync(
        Guid accountId,
        CancellationToken ct = default);

    /// <summary>
    /// Finds the id of the account that owns an email
    /// </summary>
    /// <param name="email">Email</param>
    /// <returns>The id, or null</returns>
    Task<Guid?> FindIdByEmailAsync(
        string email,
        CancellationToken ct = default);

    /// <summary>
    /// Lists the codes of the roles an account holds through itself
    /// </summary>
    /// <param name="accountId">Account id</param>
    /// <returns>Distinct role codes</returns>
    Task<string[]> GetRoleCodesAsync(
        Guid accountId,
        CancellationToken ct = default);

    /// <summary>
    /// Reads the emails of several accounts
    /// </summary>
    /// <param name="ids">Account ids</param>
    /// <returns>Emails by account id; missing accounts are absent</returns>
    Task<Dictionary<Guid, string>> GetEmailsAsync(
        Guid[] ids,
        CancellationToken ct = default);

    /// <summary>
    /// Lists the roles an account holds through itself
    /// </summary>
    /// <param name="accountId">Account id</param>
    /// <returns>A collection of role references</returns>
    Task<RoleRefDto[]> GetRolesAsync(
        Guid accountId,
        CancellationToken ct = default);

    /// <summary>
    /// Lists the accounts holding a role
    /// </summary>
    /// <param name="roleId">Role id</param>
    /// <returns>A collection of accounts, by email</returns>
    Task<AppAdminDto[]> GetRoleMembersAsync(
        Guid roleId,
        CancellationToken ct = default);
}
