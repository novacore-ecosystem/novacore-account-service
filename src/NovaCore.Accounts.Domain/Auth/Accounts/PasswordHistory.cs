using NovaCore.BuildingBlock.Domain.Attributes;

namespace NovaCore.Accounts.Domain.Auth.Accounts;

/// <summary>
/// Earlier password hash of an account.
/// </summary>
public sealed class PasswordHistory : BaseEntity<Guid>
{
    /// <summary>Account the hash belonged to.</summary>
    public Guid AccountId { get; private set; }
    /// <summary>Hashed password.</summary>
    [AuditIgnore]
    public string PasswordHash { get; private set; } = string.Empty;

    private PasswordHistory()
    {
    }

    /// <summary>
    /// Records a hash.
    /// </summary>
    /// <param name="accountId">Account id</param>
    /// <param name="passwordHash">Hashed password</param>
    /// <returns>The entry</returns>
    internal static PasswordHistory Record(
        Guid accountId,
        string passwordHash)
        => new()
        {
            Id = Guid.CreateVersion7(),
            AccountId = accountId,
            PasswordHash = passwordHash,
        };
}
