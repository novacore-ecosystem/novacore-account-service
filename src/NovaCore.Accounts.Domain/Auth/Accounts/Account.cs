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
    /// <summary>New address waiting for its code; null when no change is pending.</summary>
    public Email? PendingEmail { get; private set; }
    /// <summary>Hash of the code sent to confirm the address.</summary>
    [AuditIgnore]
    public string? EmailVerificationCodeHash { get; private set; }
    /// <summary>End of validity of the code.</summary>
    public DateTime? EmailVerificationExpiresAt { get; private set; }
    /// <summary>When the last code was sent.</summary>
    public DateTime? EmailVerificationSentAt { get; private set; }
    /// <summary>Wrong codes entered since the last send.</summary>
    public int EmailVerificationFailedCount { get; private set; }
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
    /// <summary>Client the account was created from.</summary>
    public Guid? CreatedByClientId { get; private set; }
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
    /// <param name="createdByClientId">Client the account comes from</param>
    /// <returns>The account</returns>
    public static Account Create(
        Guid id,
        string username,
        Email email,
        string passwordHash,
        AccountStatus status = AccountStatus.Active,
        Guid? createdByClientId = null)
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
            CreatedByClientId = createdByClientId,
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
    /// Changes the sign-in name.
    /// </summary>
    /// <param name="username">New sign-in name</param>
    public void ChangeUsername(string username)
    {
        Guard.NotEmpty(username, "Username");

        Username = NormalizeUsername(username);
    }

    /// <summary>
    /// Marks the email as confirmed.
    /// </summary>
    public void ConfirmEmail()
    {
        EmailConfirmed = true;
        EmailVerificationCodeHash = null;
        EmailVerificationExpiresAt = null;
        EmailVerificationFailedCount = 0;
    }

    /// <summary>
    /// Whether a new confirmation code may be sent now.
    /// </summary>
    /// <param name="minInterval">Least time between two sends</param>
    /// <param name="now">Current moment</param>
    /// <returns>True when allowed</returns>
    public bool CanSendEmailVerification(
        TimeSpan minInterval,
        DateTime now)
        => !EmailConfirmed && (EmailVerificationSentAt is null || now - EmailVerificationSentAt >= minInterval);

    /// <summary>
    /// Stores a new confirmation code and resets the failure count.
    /// </summary>
    /// <param name="codeHash">Hash of the code</param>
    /// <param name="expiresAt">End of validity of the code</param>
    /// <param name="now">Current moment</param>
    public void IssueEmailVerification(
        string codeHash,
        DateTime expiresAt,
        DateTime now)
    {
        Guard.NotEmpty(codeHash, "Code hash");

        EmailVerificationCodeHash = codeHash;
        EmailVerificationExpiresAt = expiresAt;
        EmailVerificationSentAt = now;
        EmailVerificationFailedCount = 0;
    }

    /// <summary>
    /// Checks a code and confirms the email when it matches.
    /// </summary>
    /// <param name="codeHash">Hash of the code entered</param>
    /// <param name="maxFailures">Wrong codes allowed per sent code</param>
    /// <param name="now">Current moment</param>
    /// <returns>True when the email became confirmed</returns>
    public bool TryConfirmEmail(
        string codeHash,
        int maxFailures,
        DateTime now)
    {
        if (EmailConfirmed) return true;

        var isCodeRight = IsVerificationCodeRight(
            codeHash,
            maxFailures,
            now);
        if (!isCodeRight)
            return false;

        ConfirmEmail();

        return true;
    }

    /// <summary>
    /// Starts a change of the address; it applies once the code sent to the new address is confirmed.
    /// </summary>
    /// <param name="newEmail">New address</param>
    /// <param name="codeHash">Hash of the code</param>
    /// <param name="expiresAt">End of validity of the code</param>
    /// <param name="now">Current moment</param>
    public void RequestEmailChange(
        Email newEmail,
        string codeHash,
        DateTime expiresAt,
        DateTime now)
    {
        PendingEmail = Email.Create(newEmail.Value.Trim().ToLowerInvariant());
        IssueEmailVerification(
            codeHash,
            expiresAt,
            now);
    }

    /// <summary>
    /// Checks a code and applies the pending address when it matches.
    /// </summary>
    /// <param name="codeHash">Hash of the code entered</param>
    /// <param name="maxFailures">Wrong codes allowed per sent code</param>
    /// <param name="now">Current moment</param>
    /// <returns>True when the address changed</returns>
    public bool TryConfirmEmailChange(
        string codeHash,
        int maxFailures,
        DateTime now)
    {
        if (PendingEmail is null || EmailVerificationCodeHash is null)
            return false;

        var pending = PendingEmail;

        var isCodeRight = IsVerificationCodeRight(
            codeHash,
            maxFailures,
            now);
        if (!isCodeRight)
            return false;

        ConfirmEmail();
        Email = pending;
        PendingEmail = null;

        return true;
    }

    /// <summary>
    /// Checks the stored confirmation code and counts a wrong attempt.
    /// </summary>
    /// <param name="codeHash">Hash of the code entered</param>
    /// <param name="maxFailures">Wrong codes allowed per sent code</param>
    /// <param name="now">Current moment</param>
    /// <returns>True when the code matches and is still valid</returns>
    private bool IsVerificationCodeRight(
        string codeHash,
        int maxFailures,
        DateTime now)
    {
        if (EmailVerificationCodeHash is null || EmailVerificationFailedCount >= maxFailures || now >= EmailVerificationExpiresAt)
            return false;

        var isCodeSame = string.Equals(
            EmailVerificationCodeHash,
            codeHash,
            StringComparison.Ordinal);
        if (isCodeSame)
            return true;

        EmailVerificationFailedCount++;

        return false;
    }

    /// <summary>
    /// Lets an account that waited for approval sign in.
    /// </summary>
    public void Approve()
    {
        if (Status == AccountStatus.PendingApproval)
            Status = AccountStatus.Active;
    }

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
    // Roles granted straight to the account.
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
