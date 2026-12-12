namespace NovaCore.Accounts.Application.Common.Permissions;

/// <summary>
/// Permission keys of this service.
/// </summary>
public static class AccountsPermissions
{
    /// <summary>
    /// Account administration.
    /// </summary>
    public static class Account
    {
        /// <summary>Read accounts.</summary>
        public const string View = "account:view";
        /// <summary>Change accounts, their roles and rank.</summary>
        public const string Manage = "account:manage";
    }

    /// <summary>
    /// Role administration.
    /// </summary>
    public static class Role
    {
        /// <summary>Read roles.</summary>
        public const string View = "role:view";
        /// <summary>Create, rename, translate and delete roles and change their permissions.</summary>
        public const string Manage = "role:manage";
        /// <summary>Choose which roles new accounts receive.</summary>
        public const string SetDefault = "role:set-default";
    }

    /// <summary>
    /// Permission catalog.
    /// </summary>
    public static class Permission
    {
        /// <summary>Read permissions.</summary>
        public const string View = "permission:view";
        /// <summary>Change permissions.</summary>
        public const string Manage = "permission:manage";
    }

    /// <summary>
    /// User administration.
    /// </summary>
    public static class User
    {
        /// <summary>Read any user.</summary>
        public const string View = "user:view";
        /// <summary>Change any user.</summary>
        public const string Manage = "user:manage";
    }
}
