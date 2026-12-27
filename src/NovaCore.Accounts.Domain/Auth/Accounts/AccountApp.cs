using NovaCore.BuildingBlock.Domain.Attributes;

namespace NovaCore.Accounts.Domain.Auth.Accounts;

/// <summary>
/// Link between an account and an app, with an optional password of its own
/// </summary>
public sealed class AccountApp : BaseEntity<Guid>, IAuditable
{
    /// <summary>Linked account</summary>
    public Guid AccountId { get; private set; }
    /// <summary>Linked app</summary>
    public Guid AppId { get; private set; }
    /// <summary>Client the link was created from</summary>
    public Guid? LinkedByClientId { get; private set; }
    /// <summary>State of the link</summary>
    public AccountAppStatus Status { get; private set; }
    /// <summary>Password used for this app; null means the password of the account</summary>
    [AuditIgnore]
    public string? PasswordHash { get; private set; }
    /// <summary>Hash of the code sent to the owner of the email</summary>
    [AuditIgnore]
    public string? VerificationCodeHash { get; private set; }
    /// <summary>End of validity of the code</summary>
    public DateTime? VerificationExpiresAt { get; private set; }
    /// <summary>When the link became usable</summary>
    public DateTime? ActivatedAt { get; private set; }
    /// <summary>Data bag for values that depend on the app</summary>
    public AccountAppMetadata Metadata { get; private set; } = new();

    private AccountApp()
    {
    }

    // ============================================================================
    // Creation
    // A link is either confirmed at once or waits for the owner of the email.
    // ============================================================================
    #region Creation

    /// <summary>
    /// Creates a usable link
    /// </summary>
    /// <param name="accountId">Account id</param>
    /// <param name="appId">App id</param>
    /// <param name="linkedByClientId">Client the link comes from</param>
    /// <param name="passwordHash">Password for this app; null keeps the account password</param>
    /// <returns>The link</returns>
    public static AccountApp CreateActive(
        Guid accountId,
        Guid appId,
        Guid? linkedByClientId = null,
        string? passwordHash = null)
    {
        var link = Create(
            accountId,
            appId,
            linkedByClientId,
            passwordHash);
        link.Status = AccountAppStatus.Active;
        link.ActivatedAt = DateTime.UtcNow;

        return link;
    }

    /// <summary>
    /// Creates a link that waits for the owner of the email
    /// </summary>
    /// <param name="accountId">Account id</param>
    /// <param name="appId">App id</param>
    /// <param name="linkedByClientId">Client the link comes from</param>
    /// <param name="passwordHash">Password chosen for this app</param>
    /// <param name="codeHash">Hash of the code sent to the email</param>
    /// <param name="codeExpiresAt">End of validity of the code</param>
    /// <returns>The link</returns>
    public static AccountApp CreatePending(
        Guid accountId,
        Guid appId,
        Guid? linkedByClientId,
        string passwordHash,
        string codeHash,
        DateTime codeExpiresAt)
    {
        Guard.NotEmpty(passwordHash, "Password hash");

        var link = Create(
            accountId,
            appId,
            linkedByClientId,
            passwordHash);
        link.Status = AccountAppStatus.PendingVerification;
        link.StoreCode(codeHash, codeExpiresAt);

        return link;
    }

    /// <summary>
    /// Creates a link that waits for the invited person to accept
    /// </summary>
    /// <param name="accountId">Account id</param>
    /// <param name="appId">App id</param>
    /// <param name="codeHash">Hash of the invitation token</param>
    /// <param name="codeExpiresAt">End of validity of the token</param>
    /// <returns>The link</returns>
    public static AccountApp CreateInvited(
        Guid accountId,
        Guid appId,
        string codeHash,
        DateTime codeExpiresAt)
    {
        var link = Create(
            accountId,
            appId,
            linkedByClientId: null,
            passwordHash: null);
        link.Status = AccountAppStatus.PendingVerification;
        link.StoreCode(codeHash, codeExpiresAt);

        return link;
    }

    #endregion

    // ============================================================================
    // Verification
    // Confirms the owner of the email before the link can sign in.
    // ============================================================================
    #region Verification

    /// <summary>
    /// Whether a new code may be sent
    /// </summary>
    /// <returns>True when the link waits for confirmation</returns>
    public bool CanResend() => Status == AccountAppStatus.PendingVerification;

    /// <summary>
    /// Replaces the pending code and the password chosen for the app
    /// </summary>
    /// <param name="codeHash">Hash of the new code</param>
    /// <param name="codeExpiresAt">End of validity of the code</param>
    /// <param name="passwordHash">New password for this app; null keeps the current one</param>
    public void Resend(
        string codeHash,
        DateTime codeExpiresAt,
        string? passwordHash = null)
    {
        EnsurePending();

        if (passwordHash is not null)
            PasswordHash = passwordHash;

        StoreCode(codeHash, codeExpiresAt);
    }

    /// <summary>
    /// Checks a code and activates the link when it matches
    /// </summary>
    /// <param name="codeHash">Hash of the code entered</param>
    /// <returns>True when the link became active</returns>
    public bool TryConfirm(string codeHash)
    {
        EnsurePending();

        if (IsCodeExpired())
            return false;

        var isCodeSame = string.Equals(
            VerificationCodeHash,
            codeHash,
            StringComparison.Ordinal);
        if (!isCodeSame) return false;

        Status = AccountAppStatus.Active;
        ActivatedAt = DateTime.UtcNow;
        VerificationCodeHash = null;
        VerificationExpiresAt = null;

        return true;
    }

    /// <summary>
    /// Accepts an invitation and optionally sets a password for the app
    /// </summary>
    /// <param name="codeHash">Hash of the invitation token</param>
    /// <param name="passwordHash">Password for this app; null keeps the current one</param>
    /// <returns>True when the link became active</returns>
    public bool TryAccept(
        string codeHash,
        string? passwordHash)
    {
        if (!TryConfirm(codeHash)) return false;

        if (passwordHash is not null)
            PasswordHash = passwordHash;

        return true;
    }

    #endregion

    // ============================================================================
    // State and password
    // Switching the link and the password used for the app.
    // ============================================================================
    #region State and password

    /// <summary>
    /// Whether the link may sign in now
    /// </summary>
    /// <returns>True when active</returns>
    public bool CanSignIn() => Status == AccountAppStatus.Active;

    /// <summary>
    /// Switches the link on
    /// </summary>
    public void Enable()
    {
        if (Status == AccountAppStatus.Disabled)
            Status = AccountAppStatus.Active;
    }

    /// <summary>
    /// Switches the link off
    /// </summary>
    public void Disable() => Status = AccountAppStatus.Disabled;

    /// <summary>
    /// Sets the password used for this app
    /// </summary>
    /// <param name="passwordHash">Hashed password</param>
    public void SetPassword(string passwordHash)
    {
        Guard.NotEmpty(passwordHash, "Password hash");

        PasswordHash = passwordHash;
    }

    /// <summary>
    /// Goes back to the password of the account
    /// </summary>
    public void ClearPassword() => PasswordHash = null;

    /// <summary>
    /// Replaces the data bag
    /// </summary>
    /// <param name="metadata">New data bag</param>
    public void SetMetadata(AccountAppMetadata metadata)
    {
        metadata.Validate();

        Metadata = metadata;
    }

    #endregion

    /// <summary>
    /// Creates the shared part of a link
    /// </summary>
    /// <param name="accountId">Account id</param>
    /// <param name="appId">App id</param>
    /// <param name="linkedByClientId">Client the link comes from</param>
    /// <param name="passwordHash">Password for this app</param>
    /// <returns>The link</returns>
    private static AccountApp Create(
        Guid accountId,
        Guid appId,
        Guid? linkedByClientId,
        string? passwordHash)
    {
        Guard.NotEmpty(accountId, "Account id");
        Guard.NotEmpty(appId, "App id");

        return new AccountApp
        {
            Id = Guid.CreateVersion7(),
            AccountId = accountId,
            AppId = appId,
            LinkedByClientId = linkedByClientId,
            PasswordHash = passwordHash,
        };
    }

    /// <summary>
    /// Stores a freshly sent code
    /// </summary>
    /// <param name="codeHash">Hash of the code</param>
    /// <param name="codeExpiresAt">End of validity of the code</param>
    private void StoreCode(
        string codeHash,
        DateTime codeExpiresAt)
    {
        Guard.NotEmpty(codeHash, "Code hash");

        VerificationCodeHash = codeHash;
        VerificationExpiresAt = codeExpiresAt;
    }

    /// <summary>
    /// Whether the stored code is past its end
    /// </summary>
    /// <returns>True when expired or missing</returns>
    private bool IsCodeExpired() => VerificationExpiresAt is null || VerificationExpiresAt <= DateTime.UtcNow;

    /// <summary>
    /// Fails unless the link waits for confirmation
    /// </summary>
    private void EnsurePending()
    {
        if (Status != AccountAppStatus.PendingVerification)
            throw ExceptionFactory.InvalidState("The link is not waiting for confirmation.");
    }
}
