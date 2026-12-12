namespace NovaCore.Accounts.Domain.Users;

/// <summary>
/// Request to prove something about a user.
/// </summary>
public sealed class UserVerification : BaseEntity<Guid>, IAuditable
{
    /// <summary>User being verified.</summary>
    public Guid UserId { get; private set; }
    /// <summary>What is verified.</summary>
    public VerificationType VerificationType { get; private set; }
    /// <summary>Outcome so far.</summary>
    public VerificationStatus VerificationStatus { get; private set; }
    /// <summary>When it was confirmed.</summary>
    public DateTime? VerifiedAt { get; private set; }
    /// <summary>When it timed out.</summary>
    public DateTime? ExpiredAt { get; private set; }
    /// <summary>Reviewer note.</summary>
    public string? Note { get; private set; }

    private UserVerification()
    {
    }

    /// <summary>
    /// Opens a pending request.
    /// </summary>
    /// <param name="userId">User id</param>
    /// <param name="verificationType">What is verified</param>
    /// <param name="note">Note</param>
    /// <returns>The request</returns>
    internal static UserVerification Request(
        Guid userId,
        VerificationType verificationType,
        string? note)
        => new()
        {
            Id = Guid.CreateVersion7(),
            UserId = userId,
            VerificationType = verificationType,
            VerificationStatus = VerificationStatus.Pending,
            Note = note,
        };

    // ============================================================================
    // Decision
    // A pending request ends once, as verified, rejected or expired.
    // ============================================================================
    #region Decision

    /// <summary>
    /// Confirms the request.
    /// </summary>
    internal void Verify()
    {
        EnsurePending();

        VerificationStatus = VerificationStatus.Verified;
        VerifiedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Refuses the request.
    /// </summary>
    /// <param name="note">Reason</param>
    internal void Reject(string? note)
    {
        EnsurePending();

        VerificationStatus = VerificationStatus.Rejected;
        Note = note ?? Note;
    }

    /// <summary>
    /// Marks the request as timed out.
    /// </summary>
    internal void Expire()
    {
        EnsurePending();

        VerificationStatus = VerificationStatus.Expired;
        ExpiredAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Throws unless the request is pending.
    /// </summary>
    private void EnsurePending()
    {
        if (VerificationStatus != VerificationStatus.Pending)
            throw ExceptionFactory.InvalidState("Only a pending verification can change state.");
    }

    #endregion
}
