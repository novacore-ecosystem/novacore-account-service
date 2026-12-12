namespace NovaCore.Accounts.Application.Features.Auth.Permissions.DTOs;

public sealed record PermissionCatalogChange(
    PermissionCatalogEntry[] Present,
    string[] Removed);

public sealed record PermissionCatalogEntry(
    string Key,
    string Group,
    string[] Providers);

public sealed record PermissionCatalogResult(
    int Created,
    int Activated,
    int Deprecated,
    int Deleted);
