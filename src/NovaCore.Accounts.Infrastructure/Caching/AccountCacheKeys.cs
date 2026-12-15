namespace NovaCore.Accounts.Infrastructure.Caching;

public static class AccountCacheKeys
{
    /// <summary>Key format of an account snapshot; the argument is the account id.</summary>
    public const string Snapshot = "accounts:snapshot:{0}";
    /// <summary>Key of the root account ids.</summary>
    public const string RootAccounts = "accounts:protected:root-accounts";
    /// <summary>Key of the static role ids.</summary>
    public const string StaticRoles = "accounts:protected:static-roles";
    /// <summary>Key format of the wrong passwords of a subject; the argument is the subject.</summary>
    public const string LoginAttempts = "accounts:attempts:login:{0}";
    /// <summary>Key format of the wrong codes of a subject; the arguments are the purpose and the subject.</summary>
    public const string CodeAttempts = "accounts:attempts:code:{0}:{1}";
    /// <summary>Key format of the wait before the next code send; the arguments are the purpose and the subject.</summary>
    public const string CodeResend = "accounts:resend:{0}:{1}";
    /// <summary>Key format of a pending password reset code; the argument is the account id.</summary>
    public const string PasswordResetCode = "accounts:password-reset:{0}";
}
