namespace NovaCore.Accounts.Domain.Users;

/// <summary>
/// Way to reach a user.
/// </summary>
public sealed class UserContact : BaseEntity<Guid>, IAuditable
{
    /// <summary>User the contact belongs to.</summary>
    public Guid UserId { get; private set; }
    /// <summary>Channel.</summary>
    public ContactType ContactType { get; private set; }
    /// <summary>Address or number on the channel.</summary>
    public string Value { get; private set; } = string.Empty;
    /// <summary>Free label.</summary>
    public string? Label { get; private set; }
    /// <summary>Whether it is the main contact of its channel.</summary>
    public bool IsPrimary { get; private set; }
    /// <summary>Whether the owner proved it.</summary>
    public bool IsVerified { get; private set; }
    /// <summary>When it was verified.</summary>
    public DateTime? VerifiedAt { get; private set; }

    private UserContact()
    {
    }

    /// <summary>
    /// Creates an unverified contact.
    /// </summary>
    /// <param name="userId">User id</param>
    /// <param name="contactType">Channel</param>
    /// <param name="value">Address or number</param>
    /// <param name="label">Free label</param>
    /// <param name="isPrimary">Is the main contact of its channel</param>
    /// <returns>The contact</returns>
    internal static UserContact Create(
        Guid userId,
        ContactType contactType,
        string value,
        string? label,
        bool isPrimary)
    {
        Guard.NotEmpty(value, "Contact value");

        return new UserContact
        {
            Id = Guid.CreateVersion7(),
            UserId = userId,
            ContactType = contactType,
            Value = value,
            Label = label,
            IsPrimary = isPrimary,
        };
    }

    // ============================================================================
    // State
    // Primary flag, proof of ownership and content.
    // ============================================================================
    #region State

    /// <summary>
    /// Sets or clears the primary flag.
    /// </summary>
    /// <param name="isPrimary">Is the main contact</param>
    internal void SetPrimary(bool isPrimary) => IsPrimary = isPrimary;

    /// <summary>
    /// Marks the contact as proven.
    /// </summary>
    internal void Verify()
    {
        IsVerified = true;
        VerifiedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Replaces the value and drops the proof.
    /// </summary>
    /// <param name="value">Address or number</param>
    internal void ChangeValue(string value)
    {
        Guard.NotEmpty(value, "Contact value");

        Value = value;
        IsVerified = false;
        VerifiedAt = null;
    }

    #endregion
}
