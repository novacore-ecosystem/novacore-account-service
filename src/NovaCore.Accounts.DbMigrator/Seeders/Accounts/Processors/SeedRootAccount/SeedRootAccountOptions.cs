using NovaCore.BuildingBlock.Migration.Processors;

namespace NovaCore.Accounts.DbMigrator.Seeders.Accounts.Processors.SeedRootAccount;

public sealed class SeedRootAccountOptions : ProcessorOptions
{
    /// <summary>Fixed id of the root account.</summary>
    public Guid Id { get; set; }
    /// <summary>Sign-in name.</summary>
    public string Username { get; set; } = string.Empty;
    /// <summary>Contact address.</summary>
    public string Email { get; set; } = string.Empty;
    /// <summary>Initial password.</summary>
    public string Password { get; set; } = string.Empty;
}
