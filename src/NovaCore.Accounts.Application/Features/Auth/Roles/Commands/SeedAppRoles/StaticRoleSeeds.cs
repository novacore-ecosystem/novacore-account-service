using NovaCore.Accounts.Application.Common.Permissions;
using NovaCore.Accounts.Application.Features.Auth.Roles.DTOs;
using NovaCore.Accounts.Domain.Auth.Constants;

namespace NovaCore.Accounts.Application.Features.Auth.Roles.Commands.SeedAppRoles;

/// <summary>
/// The static roles every app of a tenant starts with
/// </summary>
public static class StaticRoleSeeds
{
    /// <summary>The roles, in the order they are created</summary>
    public static readonly StaticRoleSeed[] All =
    [
        new(
            StaticRoleCodes.SystemAdmin,
            "System administrator",
            "Manages the members and roles of the app",
            false,
            [
                AccountsPermissions.Account.View,
                AccountsPermissions.Account.Invite,
                AccountsPermissions.Account.Approve,
                AccountsPermissions.Account.Update,
                AccountsPermissions.Account.AssignRole,
                AccountsPermissions.Role.View,
                AccountsPermissions.Role.Create,
                AccountsPermissions.Role.Update,
                AccountsPermissions.Role.Delete,
                AccountsPermissions.Role.AssignPermission,
            ]),
        new(
            StaticRoleCodes.User,
            "User",
            "Given to everyone who registers on the app",
            true,
            []),
    ];
}
