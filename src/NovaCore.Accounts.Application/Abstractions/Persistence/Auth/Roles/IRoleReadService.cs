namespace NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Roles;

public interface IRoleReadService
{
    /// <summary>
    /// Finds the id of a role by its code.
    /// </summary>
    /// <param name="code">Role code</param>
    /// <returns>The id, or null</returns>
    Task<Guid?> FindIdByCodeAsync(
        string code,
        CancellationToken ct = default);
}
