namespace NovaCore.Accounts.Domain.Auth.Positions;

/// <summary>
/// Role carried by a position.
/// </summary>
public sealed class PositionRole : BaseEntity
{
    /// <summary>Position that carries the role.</summary>
    public Guid PositionId { get; private set; }
    /// <summary>Carried role.</summary>
    public Guid RoleId { get; private set; }

    private PositionRole()
    {
    }

    /// <summary>
    /// Creates a link.
    /// </summary>
    /// <param name="positionId">Position id</param>
    /// <param name="roleId">Role id</param>
    /// <returns>The link</returns>
    internal static PositionRole Create(
        Guid positionId,
        Guid roleId)
        => new()
        {
            PositionId = positionId,
            RoleId = roleId,
        };
}
