using NovaCore.BuildingBlock.Domain.Attributes;

namespace NovaCore.Accounts.Domain.Auth.Accounts;

/// <summary>
/// Long-lived credential that renews an access token.
/// </summary>
public sealed class RefreshToken : BaseEntity<Guid>
{
    /// <summary>Account the token belongs to.</summary>
    public Guid AccountId { get; private set; }
    /// <summary>Session the token belongs to.</summary>
    public Guid? SessionId { get; private set; }
    /// <summary>Id of the access token it was issued with.</summary>
    public Guid JwtId { get; private set; }
    /// <summary>Hash of the token value.</summary>
    [AuditIgnore]
    public string TokenHash { get; private set; } = string.Empty;
    /// <summary>End of validity.</summary>
    public DateTime ExpiresAt { get; private set; }
    /// <summary>Whether it was revoked.</summary>
    public bool IsRevoked { get; private set; }
    /// <summary>When it was revoked.</summary>
    public DateTime? RevokedAt { get; private set; }
    /// <summary>Why it was revoked.</summary>
    public RevocationReason? RevokedReason { get; private set; }

    private RefreshToken()
    {
    }

    /// <summary>
    /// Whether the token can still be used.
    /// </summary>
    public bool IsUsable => !IsRevoked && ExpiresAt > DateTime.UtcNow;

    /// <summary>
    /// Issues a token.
    /// </summary>
    /// <param name="accountId">Account id</param>
    /// <param name="jwtId">Access token id</param>
    /// <param name="tokenHash">Hash of the token value</param>
    /// <param name="expiresAt">End of validity</param>
    /// <param name="sessionId">Session id</param>
    /// <returns>The token</returns>
    public static RefreshToken Issue(
        Guid accountId,
        Guid jwtId,
        string tokenHash,
        DateTime expiresAt,
        Guid? sessionId = null)
    {
        Guard.NotEmpty(tokenHash, "Token hash");

        return new RefreshToken
        {
            Id = Guid.CreateVersion7(),
            AccountId = accountId,
            SessionId = sessionId,
            JwtId = jwtId,
            TokenHash = tokenHash,
            ExpiresAt = expiresAt,
        };
    }

    /// <summary>
    /// Revokes the token; repeating it changes nothing.
    /// </summary>
    /// <param name="reason">Why it is revoked</param>
    public void Revoke(RevocationReason reason)
    {
        if (IsRevoked) return;

        IsRevoked = true;
        RevokedAt = DateTime.UtcNow;
        RevokedReason = reason;
    }
}
