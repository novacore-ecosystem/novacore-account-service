using NovaCore.Accounts.Domain.Auth.Accounts;
using NovaCore.BuildingBlock.Persistence.Repository;

namespace NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;

public interface IAccountRepository : ICrudRepository<Account, Guid>
{
    /// <summary>
    /// Changes an account loaded with its password history
    /// </summary>
    /// <param name="id">Account id</param>
    /// <param name="change">Change to apply</param>
    Task UpdateWithPasswordHistoryAsync(
        Guid id,
        Action<Account> change,
        CancellationToken ct = default);

    /// <summary>
    /// Changes an account loaded with its roles
    /// </summary>
    /// <param name="id">Account id</param>
    /// <param name="change">Change to apply</param>
    Task UpdateWithRolesAsync(
        Guid id,
        Action<Account> change,
        CancellationToken ct = default);

    /// <summary>
    /// Makes every holder of a role sign in again, at once
    /// </summary>
    /// <param name="roleId">Role id</param>
    Task BumpAuthVersionOfRoleHoldersAsync(
        Guid roleId,
        CancellationToken ct = default);
}
