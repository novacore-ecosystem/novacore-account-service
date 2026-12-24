namespace NovaCore.Accounts.Application.Abstractions.Settings;

public sealed class RootClientSettings
{
    /// <summary>Configuration section name</summary>
    public const string Section = "RootClient";

    /// <summary>Key of the root console client, read from the vault; empty means none is configured</summary>
    public string Key { get; set; } = string.Empty;
}
