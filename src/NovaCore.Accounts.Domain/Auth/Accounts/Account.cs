using NovaCore.BuildingBlock.Domain.Attributes;

namespace NovaCore.Accounts.Domain.Auth.Accounts;

/// <summary>
/// Sign-in identity of a person or service.
/// </summary>
public sealed class Account : AggregateRoot<Guid>, IAuditable
{
    /// <summary>Sign-in name, lowercase.</summary>
    public string Username { get; private set; } = string.Empty;
    /// <summary>Contact address.</summary>
    public Email Email { get; private set; } = null!;
    /// <summary>Whether the address was confirmed.</summary>
    public bool EmailConfirmed { get; private set; }
    /// <summary>Hashed password.</summary>
    [AuditIgnore]
    public string PasswordHash { get; private set; } = string.Empty;
    /// <summary>Lifecycle state.</summary>
    public AccountStatus Status { get; private set; }
    /// <summary>Administrative rank; a higher level outranks a lower one.</summary>
    public int Level { get; private set; }
    /// <summary>Failed sign-ins since the last success.</summary>
    public int FailedLoginCount { get; private set; }
    /// <summary>Last successful sign in.</summary>
    public DateTime? LastLoginAt { get; private set; }
    /// <summary>Roles granted directly.</summary>
    public ICollection<AccountRole> Roles { get; private set; } = [];
    /// <summary>Positions held now or before.</summary>
    public ICollection<AccountPosition> Positions { get; private set; } = [];
    /// <summary>Earlier password hashes.</summary>
    public ICollection<PasswordHistory> PasswordHistories { get; private set; } = [];

    private Account()
    {
    }

    /// <summary>
    /// Creates an account.
    /// </summary>
    /// <param name="id">Account id</param>
    /// <param name="username">Sign-in name</param>
    /// <param name="email">Email</param>
    /// <param name="passwordHash">Hashed password</param>
    /// <param name="status">Initial state</param>
    /// <returns>The account</returns>
    public static Account Create(
        Guid id,
        string username,
        Email email,
        string passwordHash,
        AccountStatus status = AccountStatus.Active)
    {
        Guard.NotEmpty(id, "Account id");
        Guard.NotEmpty(username, "Username");
        Guard.NotEmpty(passwordHash, "Password hash");

        return new Account
        {
            Id = id,
            Username = NormalizeUsername(username),
            Email = Email.Create(email.Value.Trim().ToLowerInvariant()),
            PasswordHash = passwordHash,
            Status = status,
        };
    }

    /// <summary>
    /// Normalizes a sign-in name for storage and lookup.
    /// </summary>
    /// <param name="username">Sign-in name</param>
    /// <returns>Trimmed lowercase name</returns>
    public static string NormalizeUsername(string username)
        => username.Trim().ToLowerInvariant();

    // ============================================================================
    // Lifecycle
    // State changes of the account as a whole.
    // ============================================================================
    #region Lifecycle

    /// <summary>
    /// Marks the email as confirmed.
    /// </summary>
    public void ConfirmEmail() => EmailConfirmed = true;

    /// <summary>
    /// Allows sign in.
    /// </summary>
    public void Activate() => Status = AccountStatus.Active;

    /// <summary>
    /// Turns the account off.
    /// </summary>
    public void Deactivate() => Status = AccountStatus.Inactive;

    /// <summary>
    /// Blocks sign in after failed attempts.
    /// </summary>
    public void Lock() => Status = AccountStatus.Locked;

    /// <summary>
    /// Lifts a lock and clears the failure count.
    /// </summary>
    public void Unlock()
    {
        if (Status == AccountStatus.Locked)
            Status = AccountStatus.Active;

        FailedLoginCount = 0;
    }

    /// <summary>
    /// Blocks sign in by administrator decision.
    /// </summary>
    public void Suspend() => Status = AccountStatus.Suspended;

    /// <summary>
    /// Marks the account as removed.
    /// </summary>
    public void MarkDeleted() => Status = AccountStatus.Deleted;

    /// <summary>
    /// Whether the account can sign in.
    /// </summary>
    /// <returns>True when active</returns>
    public bool CanSignIn() => Status == AccountStatus.Active;

    #endregion

    // ============================================================================
    // Authentication
    // Password and sign-in bookkeeping.
    // ============================================================================
    #region Authentication

    /// <summary>
    /// Replaces the password and keeps the old hash in the history.
    /// </summary>
    /// <param name="passwordHash">Hashed password</param>
    public void ChangePassword(string passwordHash)
    {
        Guard.NotEmpty(passwordHash, "Password hash");

        PasswordHistories.Add(PasswordHistory.Record(Id, PasswordHash));
        PasswordHash = passwordHash;
    }

    /// <summary>
    /// Counts a failed sign in and locks the account at the limit.
    /// </summary>
    /// <param name="maxAttempts">Failures allowed before the lock</param>
    public void RegisterFailedLogin(int maxAttempts)
    {
        FailedLoginCount++;

        if (FailedLoginCount >= maxAttempts)
            Lock();
    }

    /// <summary>
    /// Records a successful sign in.
    /// </summary>
    public void RecordLogin()
    {
        FailedLoginCount = 0;
        LastLoginAt = DateTime.UtcNow;
    }

    #endregion

    // ============================================================================
    // Roles
    // Roles granted straight to the account, beside those of its positions.
    // ============================================================================
    #region Roles

    /// <summary>
    /// Grants a role.
    /// </summary>
    /// <param name="roleId">Role id</param>
    public void AssignRole(Guid roleId)
    {
        if (Roles.Any(x => x.RoleId == roleId))
            throw ExceptionFactory.Duplicate("Account already has this role.");

        Roles.Add(AccountRole.Create(Id, roleId));
    }

    /// <summary>
    /// Withdraws a role.
    /// </summary>
    /// <param name="roleId">Role id</param>
    public void RemoveRole(Guid roleId)
    {
        var role = Roles.FirstOrDefault(x => x.RoleId == roleId);
        if (role is null) return;

        Roles.Remove(role);
    }

    /// <summary>
    /// Replaces the directly granted roles.
    /// </summary>
    /// <param name="roleIds">Wanted role ids</param>
    public void ReplaceRoles(IReadOnlyCollection<Guid> roleIds)
    {
        foreach (var role in Roles.Where(x => !roleIds.Contains(x.RoleId)).ToList())
            Roles.Remove(role);

        foreach (var roleId in roleIds.Where(id => Roles.All(x => x.RoleId != id)))
            Roles.Add(AccountRole.Create(Id, roleId));
    }

    #endregion

    // ============================================================================
    // Positions
    // Position grants are never deleted, only ended, so the history stays.
    // ============================================================================
    #region Positions

    /// <summary>
    /// Gives a position.
    /// </summary>
    /// <param name="positionId">Position id</param>
    /// <param name="assignedBy">Account that decided it</param>
    /// <param name="expiredAt">End of the grant</param>
    public void AssignPosition(
        Guid positionId,
        Guid? assignedBy = null,
        DateTime? expiredAt = null)
    {
        if (Positions.Any(x => x.PositionId == positionId && x.IsEffective))
            throw ExceptionFactory.Duplicate("Account already holds this position.");

        Positions.Add(AccountPosition.Create(Id, positionId, assignedBy, expiredAt));
    }

    /// <summary>
    /// Ends a held position.
    /// </summary>
    /// <param name="positionId">Position id</param>
    public void RevokePosition(Guid positionId)
        => Positions.FirstOrDefault(x => x.PositionId == positionId && x.IsEffective)?.Revoke();

    #endregion

    // ============================================================================
    // Level
    // Rank used to bound who may manage whom; compared by the caller.
    // ============================================================================
    #region Level

    /// <summary>
    /// Sets the administrative rank.
    /// </summary>
    /// <param name="level">Rank, zero or more</param>
    public void SetLevel(int level)
    {
        Guard.NotNegative(level, "Level");

        Level = level;
    }

    #endregion
}
