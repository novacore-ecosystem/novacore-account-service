using NovaCore.Accounts.Infrastructure.Caching;
using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.BuildingBlock.Caching.Attempts;
using NovaCore.BuildingBlock.Caching.Keys;
using NovaCore.BuildingBlock.MultiTenancy.Context;

namespace NovaCore.Accounts.Infrastructure.Security;

/// <summary>
/// Keeps wrong-password counts, wrong-code counts and resend waits in the cache
/// </summary>
public sealed class AuthAttemptGuard(
    IAttemptLimiter attemptLimiter,
    ICacheService cacheService,
    TimeProvider timeProvider,
    ICurrentTenant currentTenant,
    IOptions<AuthSettings> options) : IAuthAttemptGuard
{
    private readonly AuthSettings _settings = options.Value;

    public async Task EnsureLoginAllowedAsync(
        string subject,
        CancellationToken ct = default)
    {
        var key = LoginKey(subject);

        await EnsureNotLockedAsync(key, ct);
    }

    public async Task RegisterLoginFailureAsync(
        string subject,
        CancellationToken ct = default)
    {
        var key = LoginKey(subject);
        var policy = new AttemptPolicy(
            _settings.LoginMaxFailures,
            _settings.LoginLockDuration,
            _settings.LoginLockDuration);

        await attemptLimiter.RegisterFailureAsync(
            key,
            policy,
            ct);
    }

    public async Task ResetLoginAsync(
        string subject,
        CancellationToken ct = default)
    {
        await attemptLimiter.ResetAsync(LoginKey(subject), ct);
    }

    public async Task EnsureCodeAllowedAsync(
        AuthCodePurpose purpose,
        string subject,
        CancellationToken ct = default)
    {
        var key = CodeKey(purpose, subject);

        await EnsureNotLockedAsync(key, ct);
    }

    public async Task RegisterCodeFailureAsync(
        AuthCodePurpose purpose,
        string subject,
        CancellationToken ct = default)
    {
        var key = CodeKey(purpose, subject);
        var policy = new AttemptPolicy(
            _settings.CodeMaxFailures,
            _settings.EmailVerificationLifetime,
            _settings.CodeLockDuration);

        await attemptLimiter.RegisterFailureAsync(
            key,
            policy,
            ct);
    }

    public async Task ResetCodeAsync(
        AuthCodePurpose purpose,
        string subject,
        CancellationToken ct = default)
    {
        await attemptLimiter.ResetAsync(CodeKey(purpose, subject), ct);
    }

    public async Task StartResendAsync(
        AuthCodePurpose purpose,
        string subject,
        CancellationToken ct = default)
    {
        var key = Scope(CacheKey.Build(
            AccountCacheKeys.CodeResend,
            (int)purpose,
            Normalize(subject)));
        var now = timeProvider.GetUtcNow().UtcDateTime;

        var allowedAt = await cacheService.GetAsync<DateTime?>(key, ct);
        if (allowedAt is { } at && at > now)
            throw new TooManyRequestsException(
                at - now,
                "A code was sent a moment ago. Wait before asking for another one.");

        await cacheService.SetAsync<DateTime?>(
            key,
            now.Add(_settings.CodeResendInterval),
            _settings.CodeResendInterval,
            ct);
    }

    /// <summary>
    /// Fails when the key is locked
    /// </summary>
    /// <param name="key">Limiter key</param>
    private async Task EnsureNotLockedAsync(
        string key,
        CancellationToken ct)
    {
        var state = await attemptLimiter.GetAsync(key, ct);
        if (state.LockedFor is { } wait)
            throw new TooManyRequestsException(wait, "Too many wrong attempts. Try again later.");
    }

    private string LoginKey(string subject)
        => Scope(CacheKey.Build(AccountCacheKeys.LoginAttempts, Normalize(subject)));

    private string CodeKey(
        AuthCodePurpose purpose,
        string subject)
        => Scope(CacheKey.Build(
            AccountCacheKeys.CodeAttempts,
            (int)purpose,
            Normalize(subject)));

    private string Scope(string key)
        => AccountCacheKeys.ForTenant(key, currentTenant.Id);

    private static string Normalize(
        string subject) => subject.Trim().ToLowerInvariant();
}
