namespace NovaCore.Accounts.Domain.Auth.Accounts;

/// <summary>
/// Position held by an account, kept after it ends.
/// </summary>
public sealed class AccountPosition : BaseEntity<Guid>, IAuditable
{
    /// <summary>Account that holds the position.</summary>
    public Guid AccountId { get; private set; }
    /// <summary>Position held.</summary>
    public Guid PositionId { get; private set; }
    /// <summary>When it was given.</summary>
    public DateTime AssignedAt { get; private set; }
    /// <summary>Account that decided it.</summary>
    public Guid? AssignedBy { get; private set; }
    /// <summary>End of the grant.</summary>
    public DateTime? ExpiredAt { get; private set; }
    /// <summary>When it was withdrawn.</summary>
    public DateTime? RevokedAt { get; private set; }
    /// <summary>Grant state.</summary>
    public AccountPositionStatus Status { get; private set; }

    private AccountPosition()
    {
    }

    /// <summary>
    /// Whether the grant is in force now.
    /// </summary>
    public bool IsEffective
        => Status == AccountPositionStatus.Active && (ExpiredAt is null || ExpiredAt > DateTime.UtcNow);

    /// <summary>
    /// Creates an active grant.
    /// </summary>
    /// <param name="accountId">Account id</param>
    /// <param name="positionId">Position id</param>
    /// <param name="assignedBy">Account that decided it</param>
    /// <param name="expiredAt">End of the grant</param>
    /// <returns>The grant</returns>
    internal static AccountPosition Create(
        Guid accountId,
        Guid positionId,
        Guid? assignedBy,
        DateTime? expiredAt)
        => new()
        {
            Id = Guid.CreateVersion7(),
            AccountId = accountId,
            PositionId = positionId,
            AssignedAt = DateTime.UtcNow,
            AssignedBy = assignedBy,
            ExpiredAt = expiredAt,
            Status = AccountPositionStatus.Active,
        };

    /// <summary>
    /// Withdraws the grant.
    /// </summary>
    internal void Revoke()
    {
        EnsureActive();

        Status = AccountPositionStatus.Revoked;
        RevokedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Marks the grant as past its end.
    /// </summary>
    internal void Expire()
    {
        EnsureActive();

        Status = AccountPositionStatus.Expired;
    }

    /// <summary>
    /// Throws unless the grant is active.
    /// </summary>
    private void EnsureActive()
    {
        if (Status != AccountPositionStatus.Active)
            throw ExceptionFactory.InvalidState("Only an active position grant can change state.");
    }
}
