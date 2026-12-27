namespace NovaCore.Accounts.Domain.Auth.Constants;

/// <summary>
/// Codes of the static roles every app of a tenant has
/// </summary>
public static class StaticRoleCodes
{
    /// <summary>Administrator of the app inside the tenant; only root changes it or its holders</summary>
    public const string SystemAdmin = "system_admin";
    /// <summary>Ordinary user of the app; given to everyone who registers</summary>
    public const string User = "user";
}
