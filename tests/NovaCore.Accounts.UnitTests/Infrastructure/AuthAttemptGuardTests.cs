using Microsoft.Extensions.Options;

using NovaCore.Accounts.Application.Abstractions.Security;
using NovaCore.Accounts.Infrastructure.Security;
using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.BuildingBlock.Caching;
using NovaCore.BuildingBlock.Caching.Attempts;

namespace NovaCore.Accounts.UnitTests.Infrastructure;

public sealed class AuthAttemptGuardTests
{
    private readonly IAttemptLimiter _limiter = Substitute.For<IAttemptLimiter>();
    private readonly ICacheService _cache = Substitute.For<ICacheService>();
    private readonly AuthSettings _settings = new();
    private readonly AuthAttemptGuard _guard;

    public AuthAttemptGuardTests()
    {
        _limiter
            .GetAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(AttemptState.None);
        _guard = new AuthAttemptGuard(
            _limiter,
            _cache,
            TimeProvider.System,
            Options.Create(_settings));
    }

    [Fact]
    public async Task EnsureLoginAllowedAsync_Locked_ThrowsTooManyRequestsWithTheWait()
    {
        _limiter
            .GetAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(new AttemptState(5, TimeSpan.FromMinutes(4)));

        var error = await Should.ThrowAsync<TooManyRequestsException>(() => _guard.EnsureLoginAllowedAsync("Root"));

        error.RetryAfter.ShouldBe(TimeSpan.FromMinutes(4));
    }

    [Fact]
    public async Task EnsureLoginAllowedAsync_NotLocked_Passes()
        => await Should.NotThrowAsync(() => _guard.EnsureLoginAllowedAsync("root"));

    [Fact]
    public async Task RegisterLoginFailureAsync_UsesFiveFailuresAndFiveMinutes()
    {
        await _guard.RegisterLoginFailureAsync("Root");

        await _limiter.Received(1).RegisterFailureAsync(
            Arg.Is<string>(x => x!.Contains("root")),
            Arg.Is<AttemptPolicy>(x => x!.MaxAttempts == 5 && x.LockDuration == TimeSpan.FromMinutes(5)),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task RegisterCodeFailureAsync_UsesThreeFailuresAndOneMinute()
    {
        await _guard.RegisterCodeFailureAsync(
            AuthCodePurpose.EmailConfirmation,
            "root");

        await _limiter.Received(1).RegisterFailureAsync(
            Arg.Any<string>(),
            Arg.Is<AttemptPolicy>(x => x!.MaxAttempts == 3 && x.LockDuration == TimeSpan.FromMinutes(1)),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task StartResendAsync_FirstCall_StartsTheWait()
    {
        await _guard.StartResendAsync(AuthCodePurpose.PasswordReset, "root");

        await _cache.Received(1).SetAsync<DateTime?>(
            Arg.Any<string>(),
            Arg.Any<DateTime?>(),
            TimeSpan.FromMinutes(1),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task StartResendAsync_WithinTheWait_ThrowsTooManyRequests()
    {
        _cache
            .GetAsync<DateTime?>(
                Arg.Any<string>(),
                Arg.Any<CancellationToken>())
            .Returns(DateTime.UtcNow.AddSeconds(40));

        var error = await Should.ThrowAsync<TooManyRequestsException>(() => _guard.StartResendAsync(
            AuthCodePurpose.PasswordReset,
            "root"));

        error.RetryAfter.ShouldBeGreaterThan(TimeSpan.FromSeconds(30));
        await _cache
            .DidNotReceiveWithAnyArgs()
            .SetAsync<DateTime?>(
                default!,
                default,
                default,
                default);
    }

    [Fact]
    public async Task StartResendAsync_AfterTheWait_StartsAgain()
    {
        _cache
            .GetAsync<DateTime?>(
                Arg.Any<string>(),
                Arg.Any<CancellationToken>())
            .Returns(DateTime.UtcNow.AddSeconds(-1));

        await Should.NotThrowAsync(() => _guard.StartResendAsync(
            AuthCodePurpose.PasswordReset,
            "root"));
    }
}
