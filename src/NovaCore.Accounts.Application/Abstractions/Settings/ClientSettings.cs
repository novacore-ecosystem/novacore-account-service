using System.Text.Json.Serialization;

namespace NovaCore.Accounts.Application.Abstractions.Settings;

/// <summary>
/// The part of the app settings that this service reads.
/// </summary>
/// <remarks>
/// A key that was never set is null and means no rule.
/// </remarks>
public sealed record ClientSettings(
    string Version,
    RegistrationSettings? Registration,
    Guid? AppId = null,
    Guid? ClientId = null,
    Guid? TenantId = null)
{
    /// <summary>Settings of a caller that presents no client: no rule applies.</summary>
    public static ClientSettings Default { get; } = new(string.Empty, null);

    /// <summary>Whether new accounts wait for an administrator.</summary>
    public bool RequiresApproval => Registration?.RequireApproval == true;

    /// <summary>
    /// Whether a field must be sent when the account is created.
    /// </summary>
    /// <param name="rule">Rule of the field</param>
    /// <returns>True when required at registration</returns>
    public static bool IsRequiredAtRegistration(FieldRule? rule)
        => rule?.Required == true && rule.Timing is null or FieldTiming.AtRegistration;
}

public sealed record RegistrationSettings(
    bool? RequireApproval,
    RegistrationFields? Fields);

public sealed record RegistrationFields(
    FieldRule? DisplayName,
    FieldRule? Phone);

public sealed record FieldRule(
    bool? Required,
    FieldTiming? Timing);

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum FieldTiming
{
    /// <summary>Sent together with the registration.</summary>
    AtRegistration,
    /// <summary>Asked after the first sign-in.</summary>
    AfterSignIn
}
