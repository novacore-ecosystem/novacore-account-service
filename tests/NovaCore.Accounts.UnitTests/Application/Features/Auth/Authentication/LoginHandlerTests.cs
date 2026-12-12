using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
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
    private readonly LoginHandler _handler;

    public LoginHandlerTests() => _handler = new LoginHandler(
        _accounts,
        _sessions,
        _passwords,
        AuthTestSupport.CreateIssuer(),
        AuthTestSupport.CreateFactory(),
        AuthTestSupport.Options());

    private static LoginCommand Command() => new(" Root ", "secret", "127.0.0.1", "agent");

    [Fact]
    public async Task Handle_UnknownAccount_ThrowsUnauthorized()
    {
        _accounts.FindByLoginAsync("root", Arg.Any<CancellationToken>()).Returns((Account?)null);

        await Should.ThrowAsync<UnauthorizedException>(() => _handler.Handle(Command()));
    }

    [Fact]
    public async Task Handle_WrongPassword_RecordsFailureAndThrows()
    {
        var account = AuthTestSupport.CreateAccount();
        _accounts.FindByLoginAsync("root", Arg.Any<CancellationToken>()).Returns(account);
        _passwords.Verify("hash", "secret").Returns(false);

        await Should.ThrowAsync<UnauthorizedException>(() => _handler.Handle(Command()));

        await _sessions.Received(1).RecordFailedLoginAsync(
            account.Id,
            "127.0.0.1",
            "agent",
            LoginResult.InvalidCredentials,
            AuthTestSupport.Settings.MaxFailedLoginAttempts,
            Arg.Any<CancellationToken>());
        await _sessions.DidNotReceiveWithAnyArgs().OpenAsync(default, default!, default, default, default!, default, default);
    }

    [Fact]
    public async Task Handle_LockedAccount_ThrowsForbidden()
    {
        var account = AuthTestSupport.CreateAccount();
        account.Lock();
        _accounts.FindByLoginAsync("root", Arg.Any<CancellationToken>()).Returns(account);
        _passwords.Verify("hash", "secret").Returns(true);

        await Should.ThrowAsync<ForbiddenException>(() => _handler.Handle(Command()));
    }

    [Fact]
    public async Task Handle_EmailNotConfirmed_ThrowsForbiddenWithClearMessage()
    {
        var account = Account.Create(Guid.CreateVersion7(), "root", Email.Create("root@novacore.local"), "hash");
        _accounts.FindByLoginAsync("root", Arg.Any<CancellationToken>()).Returns(account);
        _passwords.Verify("hash", "secret").Returns(true);

        var error = await Should.ThrowAsync<ForbiddenException>(() => _handler.Handle(Command()));

        error.Message.ShouldContain("not verified");
    }

    [Fact]
    public async Task Handle_WaitingForApproval_ThrowsForbiddenWithClearMessage()
    {
        var account = Account.Create(Guid.CreateVersion7(), "root", Email.Create("root@novacore.local"), "hash", AccountStatus.PendingApproval);
        account.ConfirmEmail();
        _accounts.FindByLoginAsync("root", Arg.Any<CancellationToken>()).Returns(account);
        _passwords.Verify("hash", "secret").Returns(true);

        var error = await Should.ThrowAsync<ForbiddenException>(() => _handler.Handle(Command()));

        error.Message.ShouldContain("approval");
    }

    [Fact]
    public async Task Handle_ValidCredentials_OpensSessionAndReturnsTokens()
    {
        var account = AuthTestSupport.CreateAccount();
        _accounts.FindByLoginAsync("root", Arg.Any<CancellationToken>()).Returns(account);
        _accounts.GetEffectivePermissionsAsync(account.Id, Arg.Any<CancellationToken>()).Returns(["role:view"]);
        _passwords.Verify("hash", "secret").Returns(true);

        var result = await _handler.Handle(Command());

        result.AccessToken.ShouldBe("access");
        result.RefreshToken.ShouldBe("refresh");
        await _sessions.Received(1).OpenAsync(
            account.Id,
            "127.0.0.1",
            "agent",
            Arg.Any<Guid>(),
            "refresh-hash",
            result.RefreshTokenExpiresAt,
            Arg.Any<CancellationToken>());
    }
}
