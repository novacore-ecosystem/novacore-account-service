namespace NovaCore.Accounts.Domain.Auth.Enums;

/// <summary>
/// Why a session or token was revoked.
/// </summary>
public enum RevocationReason : short
{
    /// <summary>The user signed out.</summary>
    UserLogout = 0,
    /// <summary>An administrator revoked it.</summary>
    AdminForced = 1,
    /// <summary>The password changed.</summary>
    PasswordChanged = 2,
    /// <summary>Suspicious activity.</summary>
    SuspiciousActivity = 3,
    /// <summary>Replaced by a newer one.</summary>
    Superseded = 4,
}
