namespace NovaCore.Accounts.Domain.Auth.Accounts;

/// <summary>
/// Period an account stays signed in from one device
/// </summary>
public sealed class Session : BaseEntity<Guid>
{
    /// <summary>Account that signed in</summary>
    public Guid AccountId { get; private set; }
    /// <summary>Device used, when known</summary>
    public Guid? DeviceId { get; private set; }
    /// <summary>Address of the caller</summary>
    public IpAddress IpAddress { get; private set; } = null!;
    /// <summary>Client description</summary>
    public string? UserAgent { get; private set; }
    /// <summary>App the session was opened for</summary>
    public Guid? AppId { get; private set; }
    /// <summary>Client the session was opened from</summary>
    public Guid? ClientId { get; private set; }
    /// <summary>Session state</summary>
    public SessionStatus Status { get; private set; }
    /// <summary>When it started</summary>
    public DateTime StartedAt { get; private set; }
    /// <summary>Last request seen</summary>
    public DateTime LastActivityAt { get; private set; }
    /// <summary>End of validity</summary>
    public DateTime ExpiresAt { get; private set; }
    /// <summary>When it was revoked or ended</summary>
    public DateTime? RevokedAt { get; private set; }
    /// <summary>Why it was revoked or ended</summary>
    public RevocationReason? RevokedReason { get; private set; }

    private Session()
    {
    }

    /// <summary>
    /// Starts a session
    /// </summary>
    /// <param name="accountId">Account id</param>
    /// <param name="ipAddress">Address of the caller</param>
    /// <param name="expiresAt">End of validity</param>
    /// <param name="deviceId">Device id</param>
    /// <param name="userAgent">Client description</param>
    /// <param name="appId">App id</param>
    /// <param name="clientId">Client id</param>
    /// <returns>The session</returns>
    public static Session Start(
        Guid accountId,
        IpAddress ipAddress,
        DateTime expiresAt,
        Guid? deviceId = null,
        string? userAgent = null,
        Guid? appId = null,
        Guid? clientId = null)
    {
        var now = DateTime.UtcNow;

        return new Session
        {
            Id = Guid.CreateVersion7(),
            AccountId = accountId,
            DeviceId = deviceId,
            IpAddress = ipAddress,
            UserAgent = userAgent,
            AppId = appId,
            ClientId = clientId,
            Status = SessionStatus.Active,
            StartedAt = now,
            LastActivityAt = now,
            ExpiresAt = expiresAt,
        };
    }

    // ============================================================================
    // Lifecycle
    // Ending states are final; repeating one is a no-op.
    // ============================================================================
    #region Lifecycle

    /// <summary>
    /// Records a request on the session
    /// </summary>
    public void RefreshActivity()
    {
        if (Status != SessionStatus.Active)
            throw ExceptionFactory.InvalidStatus($"Cannot refresh activity on a {Status} session.");

        LastActivityAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Marks the session as past its end
    /// </summary>
    public void Expire()
    {
        if (Status == SessionStatus.Active)
            Status = SessionStatus.Expired;
    }

    /// <summary>
    /// Revokes the session
    /// </summary>
    /// <param name="reason">Why it is revoked</param>
    public void Revoke(
        RevocationReason reason) => End(SessionStatus.Revoked, reason);

    /// <summary>
    /// Ends the session at the user's request
    /// </summary>
    public void LogOut() => End(
        SessionStatus.LoggedOut,
        RevocationReason.UserLogout);

    #endregion

    /// <summary>
    /// Moves to an ending state unless already ended by revoke or logout
    /// </summary>
    /// <param name="status">Ending state</param>
    /// <param name="reason">Why it ends</param>
    private void End(
        SessionStatus status,
        RevocationReason reason)
    {
        if (Status is SessionStatus.Revoked or SessionStatus.LoggedOut) return;

        Status = status;
        RevokedAt = DateTime.UtcNow;
        RevokedReason = reason;
    }
}
