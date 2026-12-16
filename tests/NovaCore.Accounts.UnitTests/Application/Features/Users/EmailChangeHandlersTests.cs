using NovaCore.Accounts.Application.Abstractions.Caching;
using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.Accounts.Application.Abstractions.Security;
using NovaCore.Accounts.Application.Abstractions.Verification;
using NovaCore.Accounts.Application.Features.Users.Commands.ConfirmEmailChange;
using NovaCore.Accounts.Application.Features.Users.Commands.RequestEmailChange;
using NovaCore.Accounts.Domain.Auth.Accounts;
using NovaCore.BuildingBlock.Application.Abstractions.Security;
using NovaCore.BuildingBlock.Application.Abstractions.Services;
using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.BuildingBlock.Domain.ValueObjects;

using ValidationException = NovaCore.BuildingBlock.Application.Exceptions.ValidationException;

namespace NovaCore.Accounts.UnitTests.Application.Features.Users;

public sealed class EmailChangeHandlersTests
{
    private readonly ICurrentUserService _currentUser = Substitute.For<ICurrentUserService>();
    private readonly IAccountReadService _reads = Substitute.For<IAccountReadService>();
    private readonly IAccountWriteService _writes = Substitute.For<IAccountWriteService>();
    private readonly IPasswordService _passwords = Substitute.For<IPasswordService>();
    private readonly IEmailVerificationService _verification = Substitute.For<IEmailVerificationService>();
    private readonly IAuthAttemptGuard _guard = Substitute.For<IAuthAttemptGuard>();
    private readonly Account _account = Account.Create(
        Guid.CreateVersion7(),
        "jane",
        Email.Create("jane@mail.com"),
        "hash");

    public EmailChangeHandlersTests()
    {
        _currentUser.GetUserId().Returns(_account.Id);
        _reads
            .FindByIdAsync(_account.Id, Arg.Any<CancellationToken>())
            .Returns(_account);
        _passwords.Verify("hash", "secret").Returns(true);
        _verification.NewCode().Returns("123456");
        _verification
            .HashCode(Arg.Any<string>())
            .Returns(x => "hash-" + x.Arg<string>());
    }

    private RequestEmailChangeHandler RequestHandler() => new(
        _currentUser,
        _reads,
        _writes,
        _passwords,
        _guard,
        _verification,
        Microsoft.Extensions.Options.Options.Create(new AuthSettings()),
        TimeProvider.System);

    [Fact]
    public async Task Request_WrongPassword_ThrowsUnauthorized()
    {
        await Should.ThrowAsync<UnauthorizedException>(
            () => RequestHandler()
                .Handle(
                    new RequestEmailChangeCommand("new@mail.com", "wrong")));
    }

    [Fact]
    public async Task Request_TakenEmail_ThrowsConflict()
    {
        _reads
            .FindIdByEmailAsync("new@mail.com", Arg.Any<CancellationToken>())
            .Returns(Guid.CreateVersion7());

        await Should.ThrowAsync<ConflictException>(
            () => RequestHandler()
                .Handle(
                    new RequestEmailChangeCommand("new@mail.com", "secret")));
    }

    [Fact]
    public async Task Request_Valid_StoresPendingChangeAndSendsCodeToNewAddress()
    {
        await RequestHandler()
            .Handle(new RequestEmailChangeCommand("new@mail.com", "secret"));

        await _writes.Received(1).RequestEmailChangeAsync(
            _account.Id,
            Arg.Is<Email>(x => x!.Value == "new@mail.com"),
            "hash-123456",
            Arg.Any<DateTime>(),
            Arg.Any<CancellationToken>());
        await _verification
            .Received(1)
            .SendAsync(
                "new@mail.com",
                "123456",
                Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Confirm_WrongCode_ThrowsValidation()
    {
        var handler = new ConfirmEmailChangeHandler(
            _currentUser,
            _writes,
            _verification,
            Substitute.For<IAccountSnapshotCache>(),
            _guard,
            TimeProvider.System);

        await Should.ThrowAsync<ValidationException>(() => handler.Handle(
            new ConfirmEmailChangeCommand("000000")));
    }
}
