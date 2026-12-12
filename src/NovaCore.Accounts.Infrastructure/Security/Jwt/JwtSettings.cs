namespace NovaCore.Accounts.Infrastructure.Security.Jwt;

public sealed class JwtSettings
{
    /// <summary>Configuration section name.</summary>
    public const string Section = "Jwt";

    /// <summary>Shared secret that signs and verifies tokens; at least 32 characters.</summary>
    public string SecretKey { get; set; } = string.Empty;
    /// <summary>Issuer of the tokens.</summary>
    public string Issuer { get; set; } = string.Empty;
    /// <summary>Audience of the tokens.</summary>
    public string Audience { get; set; } = string.Empty;
    /// <summary>Lifetime of an access token.</summary>
    public int AccessTokenExpirationMinutes { get; set; } = 60;
}
