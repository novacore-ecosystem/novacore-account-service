namespace NovaCore.Accounts.Domain.Auth.Accounts;

/// <summary>
/// Role granted directly to an account.
/// </summary>
public sealed class AccountRole : BaseEntity
{
    /// <summary>Account that holds the role.</summary>
    public Guid AccountId { get; private set; }
    /// <summary>Granted role.</summary>
    public Guid RoleId { get; private set; }

    private AccountRole()
    {
    }

    /// <summary>
    /// Creates a grant.
    /// </summary>
    /// <param name="accountId">Account id</param>
    /// <param name="roleId">Role id</param>
    /// <returns>The grant</returns>
    internal static AccountRole Create(
        Guid accountId,
        Guid roleId)
        => new()
        {
            AccountId = accountId,
            RoleId = roleId,
        };
}
