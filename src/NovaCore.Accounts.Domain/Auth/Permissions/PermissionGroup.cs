namespace NovaCore.Accounts.Domain.Auth.Permissions;

/// <summary>
/// Set of related permissions shown together.
/// </summary>
public sealed class PermissionGroup : AggregateRoot<Guid>, IAuditable
{
    /// <summary>Stable identifier.</summary>
    public PermissionGroupCode Code { get; private set; } = null!;
    /// <summary>Position among groups.</summary>
    public int SortOrder { get; private set; }

    private PermissionGroup()
    {
    }

    /// <summary>
    /// Creates a group.
    /// </summary>
    /// <param name="code">Stable identifier</param>
    /// <param name="sortOrder">Position among groups</param>
    /// <returns>The group</returns>
    public static PermissionGroup Create(
        PermissionGroupCode code,
        int sortOrder = 0)
        => new()
        {
            Id = Guid.CreateVersion7(),
            Code = code,
            SortOrder = sortOrder,
        };

    /// <summary>
    /// Moves the group among its siblings.
    /// </summary>
    /// <param name="sortOrder">Position among groups</param>
    public void Reorder(int sortOrder) => SortOrder = sortOrder;
}
