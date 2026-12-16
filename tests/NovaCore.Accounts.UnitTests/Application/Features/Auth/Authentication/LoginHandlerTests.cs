using NSubstitute.ExceptionExtensions;

using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.Accounts.Application.Abstractions.Security;
using NovaCore.Accounts.Application.Abstractions.Settings;
using NovaCore.Accounts.Application.Features.Auth.Authentication.Commands.Login;
using NovaCore.Accounts.Domain.Auth.Accounts;
using NovaCore.Accounts.Domain.Auth.Enums;
using NovaCore.BuildingBlock.Application.Abstractions.Security;
using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.BuildingBlock.Domain.ValueObjects;

namespace NovaCore.Accounts.UnitTests.Application.Features.Auth.Authentication;

public sealed class LoginHandlerTests
{
    private readonly IAccountReadService _accounts = Substitute.For<IAccountReadService>();
    private readonly ISessionWriteService _sessions = Substitute.For<ISessionWriteService>();
    private readonly IPasswordService _passwords = Substitute.For<IPasswordService>();
    private readonly IAccountAppReadService _apps = Substitute.For<IAccountAppReadService>();
    private readonly IClientSettingsReader _settings = Substitute.For<IClientSettingsReader>();
    private readonly IAuthAttemptGuard _guard = Substitute.For<IAuthAttemptGuard>();
    private readonly LoginHandler _handler;

    public LoginHandlerTests()
    {
        _settings
            .GetAsync(Arg.Any<string?>(), Arg.Any<CancellationToken>())
            .Returns(ClientSettings.Default);
        _handler = new LoginHandler(
        _accounts,
        _apps,
        _settings,
        _sessions,
        _passwords,
        _guard,
        AuthTestSupport.CreateIssuer(),
        AuthTestSupport.CreateFactory(),
        AuthTestSupport.Options());
    }

    private static LoginCommand Command() => new(
        " Root ",
        "secret",
        "127.0.0.1",
        "agent");

    [Fact]
    public async Task Handle_UnknownAccount_ThrowsUnauthorized()
    {
        _accounts
            .FindByLoginAsync("root", Arg.Any<CancellationToken>())
            .Returns((Account?)null);

        await Should.ThrowAsync<UnauthorizedException>(() => _handler.Handle(Command()));
    }

    [Fact]
    public async Task Handle_WrongPassword_RecordsFailureAndThrows()
    {
        var account = AuthTestSupport.CreateAccount();
        _accounts
            .FindByLoginAsync("root", Arg.Any<CancellationToken>())
            .Returns(account);
        _passwords.Verify("hash", "secret").Returns(false);

        await Should.ThrowAsync<UnauthorizedException>(() => _handler.Handle(Command()));

        await _sessions.Received(1).RecordFailedLoginAsync(
            account.Id,
            "127.0.0.1",
            "agent",
            LoginResult.InvalidCredentials,
            null,
            null,
            Arg.Any<CancellationToken>());
        await _guard
            .Received(1)
            .RegisterLoginFailureAsync("root", Arg.Any<CancellationToken>());
        await _sessions
            .DidNotReceiveWithAnyArgs()
            .OpenAsync(
                default,
                default!,
                default,
                default,
                default!,
                default,
                default,
                default,
                default);
    }

    [Fact]
    public async Task Handle_SignInPaused_ThrowsTooManyRequestsBeforeReadingTheAccount()
    {
        _guard
            .EnsureLoginAllowedAsync("root", Arg.Any<CancellationToken>())
            .ThrowsAsync(new TooManyRequestsException(TimeSpan.FromMinutes(5)));

        await Should.ThrowAsync<TooManyRequestsException>(() => _handler.Handle(Command()));

        await _accounts
            .DidNotReceiveWithAnyArgs()
            .FindByLoginAsync(default!, default);
    }

    [Fact]
    public async Task Handle_UnknownAccount_CountsTheFailure()
    {
        _accounts
            .FindByLoginAsync("root", Arg.Any<CancellationToken>())
            .Returns((Account?)null);

        await Should.ThrowAsync<UnauthorizedException>(() => _handler.Handle(Command()));

        await _guard
            .Received(1)
            .RegisterLoginFailureAsync("root", Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_LockedAccount_ThrowsForbidden()
    {
        var account = AuthTestSupport.CreateAccount();
        account.Lock();
        _accounts
            .FindByLoginAsync("root", Arg.Any<CancellationToken>())
            .Returns(account);
        _passwords.Verify("hash", "secret").Returns(true);

        await Should.ThrowAsync<ForbiddenException>(() => _handler.Handle(Command()));
    }

    [Fact]
    public async Task Handle_EmailNotConfirmed_ThrowsForbiddenWithClearMessage()
    {
        var account = Account.Create(
            Guid.CreateVersion7(),
            "root",
            Email.Create("root@novacore.local"),
            "hash");
        _accounts
            .FindByLoginAsync("root", Arg.Any<CancellationToken>())
            .Returns(account);
        _passwords.Verify("hash", "secret").Returns(true);

        var error = await Should.ThrowAsync<ForbiddenException>(() => _handler.Handle(Command()));

        error.Message.ShouldContain("not verified");
    }

    [Fact]
    public async Task Handle_WaitingForApproval_ThrowsForbiddenWithClearMessage()
    {
        var account = Account.Create(
            Guid.CreateVersion7(),
            "root",
            Email.Create("root@novacore.local"),
            "hash",
            AccountStatus.PendingApproval);
        account.ConfirmEmail();
        _accounts
            .FindByLoginAsync("root", Arg.Any<CancellationToken>())
            .Returns(account);
        _passwords.Verify("hash", "secret").Returns(true);

        var error = await Should.ThrowAsync<ForbiddenException>(() => _handler.Handle(Command()));

        error.Message.ShouldContain("approval");
    }

    private static readonly Guid _appId = Guid.CreateVersion7();

    private Account SignInToApp(AccountApp? link)
    {
        var account = AuthTestSupport.CreateAccount();
        _settings
            .GetAsync("key", Arg.Any<CancellationToken>())
            .Returns(
                new ClientSettings(
                    "1",
                    null,
                    _appId,
                    Guid.CreateVersion7()));
        _accounts
            .FindByLoginAsync("root", Arg.Any<CancellationToken>())
            .Returns(account);
        _accounts
            .GetEffectivePermissionsAsync(
                account.Id,
                Arg.Any<CancellationToken>())
            .Returns([]);
        _apps
            .FindAsync(
                account.Id,
                _appId,
                Arg.Any<CancellationToken>())
            .Returns(link);
        _passwords.Verify("hash", "secret").Returns(true);

        return account;
    }

    [Fact]
    public async Task Handle_AppWithoutLink_ThrowsForbidden()
    {
        SignInToApp(null);

        await Should.ThrowAsync<ForbiddenException>(() => _handler.Handle(
            Command() with { ClientKey = "key" }));
    }

    [Fact]
    public async Task Handle_AppLinkPending_ThrowsForbidden()
    {
        SignInToApp(
            AccountApp.CreatePending(
                Guid.CreateVersion7(),
                _appId,
                null,
                "app-hash",
                "code",
                DateTime.UtcNow.AddMinutes(5)));
        _passwords.Verify("app-hash", "secret").Returns(true);

        var error = await Should.ThrowAsync<ForbiddenException>(() => _handler.Handle(
            Command() with { ClientKey = "key" }));

        error.Message.ShouldContain("not verified");
    }

    [Fact]
    public async Task Handle_ActiveLinkWithOwnPassword_UsesTheAppPassword()
    {
        var account = SignInToApp(null);
        _apps
            .FindAsync(
                account.Id,
                _appId,
                Arg.Any<CancellationToken>())
            .Returns(
                AccountApp.CreateActive(
                    account.Id,
                    _appId,
                    null,
                    "app-hash"));
        _passwords.Verify("app-hash", "secret").Returns(true);
        _passwords.Verify("hash", "secret").Returns(false);

        var result = await _handler.Handle(
            Command() with { ClientKey = "key" });

        result.AccessToken.ShouldBe("access");
    }

    [Fact]
    public async Task Handle_ValidCredentials_OpensSessionAndReturnsTokens()
    {
        var account = AuthTestSupport.CreateAccount();
        _accounts
            .FindByLoginAsync("root", Arg.Any<CancellationToken>())
            .Returns(account);
        _accounts
            .GetEffectivePermissionsAsync(
                account.Id,
                Arg.Any<CancellationToken>())
            .Returns(["role:view"]);
        _passwords.Verify("hash", "secret").Returns(true);

        var result = await _handler.Handle(Command());

        result.AccessToken.ShouldBe("access");
        result.RefreshToken.ShouldBe("refresh");
        await _guard
            .Received(1)
            .ResetLoginAsync("root", Arg.Any<CancellationToken>());
        await _sessions.Received(1).OpenAsync(
            account.Id,
            "127.0.0.1",
            "agent",
            Arg.Any<Guid>(),
            "refresh-hash",
            result.RefreshTokenExpiresAt,
            null,
            null,
            Arg.Any<CancellationToken>());
    }
}
