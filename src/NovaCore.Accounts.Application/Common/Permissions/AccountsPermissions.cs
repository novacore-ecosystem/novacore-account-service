namespace NovaCore.Accounts.Application.Common.Permissions;

/// <summary>
/// Permission keys of this service
/// </summary>
public static class AccountsPermissions
{
    /// <summary>
    /// Account administration
    /// </summary>
    public static class Account
    {
        /// <summary>Read accounts</summary>
        public const string View = "account-service:accounts:view";
        /// <summary>Change accounts, their roles and rank</summary>
        public const string Manage = "account-service:accounts:manage";
    }

    /// <summary>
    /// Role administration
    /// </summary>
    public static class Role
    {
        /// <summary>Read roles</summary>
        public const string View = "account-service:roles:view";
        /// <summary>Create, rename, translate and delete roles and change their permissions</summary>
        public const string Manage = "account-service:roles:manage";
        /// <summary>Choose which roles new accounts receive</summary>
        public const string SetDefault = "account-service:roles:set-default";
    }

    /// <summary>
    /// Permission catalog
    /// </summary>
    public static class Permission
    {
        /// <summary>Read permissions</summary>
        public const string View = "account-service:permissions:view";
        /// <summary>Change permissions</summary>
        public const string Manage = "account-service:permissions:manage";
    }

    /// <summary>
    /// User administration
    /// </summary>
    public static class User
    {
        /// <summary>Read any user</summary>
        public const string View = "account-service:users:view";
        /// <summary>Change any user</summary>
        public const string Manage = "account-service:users:manage";
    }

    /// <summary>
    /// Events that kept failing
    /// </summary>
    public static class DeadLetter
    {
        /// <summary>Read events that kept failing</summary>
        public const string View = "account-service:dead-letters:view";
        /// <summary>Run failed events again</summary>
        public const string Manage = "account-service:dead-letters:manage";
    }
}
