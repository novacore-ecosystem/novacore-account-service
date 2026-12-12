namespace NovaCore.Accounts.Infrastructure.Caching;

public sealed class AccountCacheSettings
{
    /// <summary>Configuration section name.</summary>
    public const string Section = "AccountCache";

    /// <summary>How long an account snapshot stays cached; permission changes reach callers within this time.</summary>
    public TimeSpan SnapshotTtl { get; set; } = TimeSpan.FromMinutes(2);
    /// <summary>How long the lists of root accounts and static roles stay cached.</summary>
    public TimeSpan ProtectedTtl { get; set; } = TimeSpan.FromMinutes(10);
}
