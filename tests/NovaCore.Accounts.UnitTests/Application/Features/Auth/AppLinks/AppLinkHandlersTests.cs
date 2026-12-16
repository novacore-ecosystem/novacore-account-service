using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.Accounts.Application.Abstractions.Security;
using NovaCore.Accounts.Application.Abstractions.Settings;
using NovaCore.Accounts.Application.Abstractions.Verification;
using NovaCore.Accounts.Application.Features.Auth.AppLinks.Commands.ConfirmAppLink;
using NovaCore.Accounts.Application.Features.Auth.AppLinks.Commands.LinkApp;
using NovaCore.Accounts.Domain.Auth.Accounts;
using NovaCore.Accounts.Domain.Auth.Enums;
using NovaCore.BuildingBlock.Application.Abstractions.Persistence;
using NovaCore.BuildingBlock.Application.Abstractions.Security;
using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.BuildingBlock.Domain.ValueObjects;

using ValidationException = NovaCore.BuildingBlock.Application.Exceptions.ValidationException;

namespace NovaCore.Accounts.UnitTests.Application.Features.Auth.AppLinks;

public sealed class AppLinkHandlersTests
{
    private static readonly Guid _appId = Guid.CreateVersion7();

    private readonly IAccountReadService _accounts = Substitute.For<IAccountReadService>();
    private readonly IAccountAppReadService _apps = Substitute.For<IAccountAppReadService>();
    private readonly IAccountAppWriteService _appWrites = Substitute.For<IAccountAppWriteService>();
    private readonly IPasswordService _passwords = Substitute.For<IPasswordService>();
    private readonly IEmailVerificationService _verification = Substitute.For<IEmailVerificationService>();
    private readonly IClientSettingsReader _settings = Substitute.For<IClientSettingsReader>();
    private readonly Account _account = Account.Create(
        Guid.CreateVersion7(),
        "jane",
        Email.Create("jane@mail.com"),
        "hash");

    public AppLinkHandlersTests()
    {
        _settings
            .GetAsync("key", Arg.Any<CancellationToken>())
            .Returns(
                new ClientSettings(
                    "1",
                    null,
                    _appId,
                    Guid.CreateVersion7()));
        _accounts
            .FindByLoginAsync("jane", Arg.Any<CancellationToken>())
            .Returns(_account);
        _verification.NewCode().Returns("123456");
        _verification
            .HashCode(Arg.Any<string>())
            .Returns(x => "hash-" + x.Arg<string>());
        _passwords.Verify("hash", "secret").Returns(true);
        _passwords.Hash("app-secret").Returns("app-hash");
    }

    private LinkAppHandler LinkHandler()
    {
        var unitOfWork = Substitute.For<IUnitOfWork>();
        unitOfWork
            .ExecuteTransactionAsync(
                Arg.Any<Func<Task>>(),
                Arg.Any<Func<Task>?>(),
                Arg.Any<CancellationToken>())
            .Returns(async call =>
            {
                await call.ArgAt<Func<Task>>(0)();
                return true;
            });

        return new LinkAppHandler(
            _accounts,
            _apps,
            _appWrites,
            Substitute.For<ISessionWriteService>(),
            _settings,
            _passwords,
            Substitute.For<IAuthAttemptGuard>(),
            _verification,
            Microsoft.Extensions.Options.Options.Create(new AuthSettings()),
            TimeProvider.System,
            unitOfWork);
    }

    private static LinkAppCommand Link(string password = "secret") => new(
        "jane",
        password,
        "app-secret",
        "127.0.0.1",
        "agent",
        "key");

    [Fact]
    public async Task Link_Valid_AddsPendingLinkAndSendsCode()
    {
        await LinkHandler().Handle(Link());

        await _appWrites.Received(1).AddAsync(
            Arg.Is<AccountApp>(x => x!.AppId == _appId && x.Status == AccountAppStatus.PendingVerification && x.PasswordHash == "app-hash"),
            Arg.Any<CancellationToken>());
        await _verification
            .Received(1)
            .SendAsync(
                "jane@mail.com",
                "123456",
                Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Link_WrongPassword_ThrowsUnauthorized()
    {
        await Should.ThrowAsync<UnauthorizedException>(() => LinkHandler()
            .Handle(Link("wrong")));
    }

    [Fact]
    public async Task Link_AlreadyLinked_ThrowsConflict()
    {
        _apps
            .FindAsync(
                _account.Id,
                _appId,
                Arg.Any<CancellationToken>())
            .Returns(AccountApp.CreateActive(_account.Id, _appId));

        await Should.ThrowAsync<ConflictException>(() => LinkHandler()
            .Handle(Link()));
    }

    [Fact]
    public async Task Confirm_RightCode_AsksTheServiceToConfirm()
    {
        var link = AccountApp.CreatePending(
            _account.Id,
            _appId,
            null,
            "app-hash",
            "hash-123456",
            DateTime.UtcNow.AddMinutes(5));
        _apps
            .FindAsync(
                _account.Id,
                _appId,
                Arg.Any<CancellationToken>())
            .Returns(link);
        _appWrites
            .ConfirmAsync(
                link.Id,
                "hash-123456",
                Arg.Any<CancellationToken>())
            .Returns(true);
        var handler = new ConfirmAppLinkHandler(
            _accounts,
            _apps,
            _appWrites,
            _settings,
            _verification,
            Substitute.For<IAuthAttemptGuard>());

        await handler.Handle(
            new ConfirmAppLinkCommand(
                "jane",
                "123456",
                "key"));

        await _appWrites
            .Received(1)
            .ConfirmAsync(
                link.Id,
                "hash-123456",
                Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Confirm_NoLink_ThrowsValidation()
    {
        var handler = new ConfirmAppLinkHandler(
            _accounts,
            _apps,
            _appWrites,
            _settings,
            _verification,
            Substitute.For<IAuthAttemptGuard>());

        await Should.ThrowAsync<ValidationException>(() => handler.Handle(
            new ConfirmAppLinkCommand(
                "jane",
                "123456",
                "key")));
    }
}
