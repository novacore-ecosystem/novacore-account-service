namespace NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;

public interface IProtectedSubjectReadService
{
    /// <summary>
    /// Lists the accounts that hold the root permission directly or through a role.
    /// </summary>
    /// <returns>A collection of account ids</returns>
    Task<Guid[]> GetRootAccountIdsAsync(CancellationToken ct = default);

    /// <summary>
    /// Lists the roles fixed by the platform.
    /// </summary>
    /// <returns>A collection of role ids</returns>
    Task<Guid[]> GetStaticRoleIdsAsync(CancellationToken ct = default);
}
