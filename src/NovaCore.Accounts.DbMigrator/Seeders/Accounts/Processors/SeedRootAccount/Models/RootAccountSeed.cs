namespace NovaCore.Accounts.DbMigrator.Seeders.Accounts.Processors.SeedRootAccount.Models;

public sealed class RootAccountSeed
{
    /// <summary>Fixed id of the root account; generated when empty.</summary>
    public string? Id { get; set; }
    /// <summary>Sign-in name.</summary>
    public string Username { get; set; } = string.Empty;
    /// <summary>Contact address.</summary>
    public string Email { get; set; } = string.Empty;
    /// <summary>Initial password.</summary>
    public string Password { get; set; } = string.Empty;
}