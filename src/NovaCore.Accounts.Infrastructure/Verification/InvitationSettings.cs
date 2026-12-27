namespace NovaCore.Accounts.Infrastructure.Verification;

public sealed class InvitationSettings
{
    /// <summary>Configuration section of the settings</summary>
    public const string Section = "Invitations";
    /// <summary>Address of the page that accepts an invitation</summary>
    public string AcceptUrl { get; set; } = string.Empty;
}
