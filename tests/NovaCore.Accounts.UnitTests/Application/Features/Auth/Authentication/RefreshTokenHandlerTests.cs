using NovaCore.Accounts.Application.Abstractions.Settings;
using NovaCore.Accounts.Application.Features.Auth.Authentication.Commands.RefreshToken;

namespace NovaCore.Accounts.UnitTests.Application.Features.Auth.Authentication;

public sealed class RefreshTokenHandlerTests
{
    private readonly IRefreshTokenReadService _tokens = Substitute.For<IRefreshTokenReadService>();
    private readonly IAccountReadService _accounts = Substitute.For<IAccountReadService>();
    private readonly ISessionWriteService _sessions = Substitute.For<ISessionWriteService>();
    private readonly ICurrentApp _app = Substitute.For<ICurrentApp>();
    private readonly RefreshTokenHandler _handler;

    public RefreshTokenHandlerTests() => _handler = new RefreshTokenHandler(
        _tokens,
        _accounts,
        _sessions,
        AuthTestSupport.CreateIssuer(),
        new PassThroughTenantScope(),
        AuthTestSupport.CreateVersions(),
        _app,
        AuthTestSupport.CreateFactory(),
        AuthTestSupport.Options());

    private static RefreshToken IssueToken(
        Guid accountId,
        DateTime? expiresAt = null) => RefreshToken.Issue(
        accountId,
        Guid.CreateVersion7(),
        "hash-of-old",
        expiresAt ?? DateTime.UtcNow.AddDays(1));

    [Fact]
    public async Task Handle_UnknownToken_ThrowsUnauthorized()
    {
        _tokens
            .FindByHashAsync("hash-of-old", Arg.Any<CancellationToken>())
            .Returns((RefreshToken?)null);

        await Should.ThrowAsync<UnauthorizedException>(() => _handler.Handle(
            new RefreshTokenCommand("old")));
    }

    [Fact]
    public async Task Handle_ExpiredToken_ThrowsUnauthorized()
    {
        var token = IssueToken(
            Guid.CreateVersion7(),
            DateTime.UtcNow.AddMinutes(-1));
        _tokens
            .FindByHashAsync("hash-of-old", Arg.Any<CancellationToken>())
            .Returns(token);

        await Should.ThrowAsync<UnauthorizedException>(() => _handler.Handle(
            new RefreshTokenCommand("old")));
    }

    [Fact]
    public async Task Handle_LockedAccount_ThrowsUnauthorized()
    {
        var account = AuthTestSupport.CreateAccount();
        account.Lock();
        _tokens
            .FindByHashAsync("hash-of-old", Arg.Any<CancellationToken>())
            .Returns(IssueToken(account.Id));
        _accounts
            .FindByIdAsync(account.Id, Arg.Any<CancellationToken>())
            .Returns(account);

        await Should.ThrowAsync<UnauthorizedException>(() => _handler.Handle(
            new RefreshTokenCommand("old")));
        await _sessions
            .DidNotReceiveWithAnyArgs()
            .RotateAsync(
                default,
                default,
                default!,
                default,
                default);
    }

    [Fact]
    public async Task Handle_ValidToken_RotatesAndReturnsNewTokens()
    {
        var account = AuthTestSupport.CreateAccount();
        var token = IssueToken(account.Id);
        _tokens
            .FindByHashAsync("hash-of-old", Arg.Any<CancellationToken>())
            .Returns(token);
        _accounts
            .FindByIdAsync(account.Id, Arg.Any<CancellationToken>())
            .Returns(account);
        _accounts
            .GetEffectivePermissionsAsync(
                account.Id,
                Arg.Any<Guid?>(),
                Arg.Any<CancellationToken>())
            .Returns([]);

        var result = await _handler.Handle(new RefreshTokenCommand("old"));

        result.RefreshToken.ShouldBe("refresh");
        await _sessions.Received(1).RotateAsync(
            token.Id,
            Arg.Any<Guid>(),
            "refresh-hash",
            result.RefreshTokenExpiresAt,
            Arg.Any<CancellationToken>());
    }
}
