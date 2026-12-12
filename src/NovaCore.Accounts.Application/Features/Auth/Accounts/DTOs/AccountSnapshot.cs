using NovaCore.Accounts.Application.Features.Users.DTOs;

namespace NovaCore.Accounts.Application.Features.Auth.Accounts.DTOs;

/// <summary>
/// Everything callers usually need about an account, merged once and cached.
/// </summary>
/// <remarks>
/// Add rarely-changing data here so other consumers read the cache instead of calling this service. Endpoints map it to a narrower response.
/// </remarks>
public sealed record AccountSnapshot(
    Guid Id,
    string Username,
    string Email,
    bool EmailConfirmed,
    bool IsRoot,
    UserDetailDto User,
    RoleRefDto[] Roles,
    string[] Permissions);
