namespace NovaCore.Accounts.Domain.Auth.Roles;

/// <summary>
/// Role given to a user who registers through an app
/// </summary>
public sealed class AppRegistrationRole : BaseEntity
{
    /// <summary>App the user registers through</summary>
    public Guid AppId { get; private set; }
    /// <summary>Role given at registration</summary>
    public Guid RoleId { get; private set; }

    private AppRegistrationRole()
    {
    }

    /// <summary>
    /// Creates a registration default
    /// </summary>
    /// <param name="appId">App id</param>
    /// <param name="roleId">Role id</param>
    /// <returns>The default</returns>
    public static AppRegistrationRole Create(
        Guid appId,
        Guid roleId)
        => new()
        {
            AppId = appId,
            RoleId = roleId,
        };
}
