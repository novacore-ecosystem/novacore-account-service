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
        /// <summary>Invite people and send invitations again</summary>
        public const string Invite = "account-service:accounts:invite";
        /// <summary>Approve</summary>
        public const string Approve = "account-service:accounts:approve";
        /// <summary>Change</summary>
        public const string Update = "account-service:accounts:update";
        /// <summary>Give and take roles</summary>
        public const string AssignRole = "account-service:accounts:assign-role";
    }

    /// <summary>
    /// Role administration
    /// </summary>
    public static class Role
    {
        /// <summary>Read roles</summary>
        public const string View = "account-service:roles:view";
        /// <summary>Create</summary>
        public const string Create = "account-service:roles:create";
        /// <summary>Change</summary>
        public const string Update = "account-service:roles:update";
        /// <summary>Delete</summary>
        public const string Delete = "account-service:roles:delete";
        /// <summary>Change which permissions are granted</summary>
        public const string AssignPermission = "account-service:roles:assign-permission";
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

    }

    /// <summary>
    /// User administration
    /// </summary>
    public static class User
    {
        /// <summary>Read any user</summary>
        public const string View = "account-service:users:view";
        /// <summary>Delete</summary>
        public const string Delete = "account-service:users:delete";
    }

    /// <summary>
    /// Events that kept failing
    /// </summary>
    public static class DeadLetter
    {
        /// <summary>Read events that kept failing</summary>
        public const string View = "account-service:dead-letters:view";
        /// <summary>Run failed events again</summary>
        public const string Retry = "account-service:dead-letters:retry";
    }
}
