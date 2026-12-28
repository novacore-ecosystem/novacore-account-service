using NovaCore.Accounts.Domain.Auth.Enums;

using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;

namespace NovaCore.Accounts.Application.Features.Auth.Accounts.Services;

public interface ISessionWriteService
{
    /// <summary>
    /// Records a refused sign in
    /// </summary>
    /// <param name="accountId">Account id</param>
    /// <param name="ipAddress">Address of the caller</param>
    /// <param name="userAgent">Client description</param>
    /// <param name="result">Why it was refused</param>
    /// <param name="appId">App the attempt was made for</param>
    /// <param name="clientId">Client the attempt came from</param>
    Task RecordFailedLoginAsync(
        Guid accountId,
        string ipAddress,
        string? userAgent,
        LoginResult result,
        Guid? appId = null,
        Guid? clientId = null,
        CancellationToken ct = default);

    /// <summary>
    /// Records a successful sign in and opens a session with its refresh token
    /// </summary>
    /// <param name="accountId">Account id</param>
    /// <param name="ipAddress">Address of the caller</param>
    /// <param name="userAgent">Client description</param>
    /// <param name="jwtId">Id of the access token</param>
    /// <param name="refreshTokenHash">Hash of the refresh token</param>
    /// <param name="refreshExpiresAt">End of validity of the refresh token</param>
    /// <param name="appId">App the session belongs to</param>
    /// <param name="clientId">Client the session was opened from</param>
    Task OpenAsync(
        Guid accountId,
        string ipAddress,
        string? userAgent,
        Guid jwtId,
        string refreshTokenHash,
        DateTime refreshExpiresAt,
        Guid? appId = null,
        Guid? clientId = null,
        CancellationToken ct = default);

    /// <summary>
    /// Replaces a refresh token with a new one in the same session
    /// </summary>
    /// <param name="refreshTokenId">Token being replaced</param>
    /// <param name="jwtId">Id of the new access token</param>
    /// <param name="refreshTokenHash">Hash of the new refresh token</param>
    /// <param name="refreshExpiresAt">End of validity of the new refresh token</param>
    Task RotateAsync(
        Guid refreshTokenId,
        Guid jwtId,
        string refreshTokenHash,
        DateTime refreshExpiresAt,
        CancellationToken ct = default);

    /// <summary>
    /// Revokes a refresh token and ends its session
    /// </summary>
    /// <param name="refreshTokenHash">Hash of the refresh token</param>
    /// <param name="reason">Why it is revoked</param>
    Task RevokeAsync(
        string refreshTokenHash,
        RevocationReason reason,
        CancellationToken ct = default);

    /// <summary>
    /// Revokes every refresh token of an account and ends its sessions
    /// </summary>
    /// <param name="accountId">Account id</param>
    /// <param name="reason">Why they are revoked</param>
    Task RevokeAllAsync(
        Guid accountId,
        RevocationReason reason,
        CancellationToken ct = default);
}
