namespace NovaCore.Accounts.Infrastructure.Caching;

public static class AccountCacheKeys
{
    /// <summary>Key format of an account snapshot; the argument is the account id.</summary>
    public const string Snapshot = "accounts:snapshot:{0}";
    /// <summary>Key of the root account ids.</summary>
    public const string RootAccounts = "accounts:protected:root-accounts";
    /// <summary>Key of the static role ids.</summary>
    public const string StaticRoles = "accounts:protected:static-roles";
}
