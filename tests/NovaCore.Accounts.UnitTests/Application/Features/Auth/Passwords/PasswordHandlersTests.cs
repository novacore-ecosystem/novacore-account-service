using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.Accounts.Application.Abstractions.Security;
using NovaCore.Accounts.Application.Abstractions.Verification;
using NovaCore.Accounts.Application.Features.Auth.Passwords.Commands.ChangePassword;
using NovaCore.Accounts.Application.Features.Auth.Passwords.Commands.ForgotPassword;
using NovaCore.Accounts.Application.Features.Auth.Passwords.Commands.ResetPassword;
using NovaCore.Accounts.Domain.Auth.Accounts;
using NovaCore.Accounts.Domain.Auth.Enums;
using NovaCore.BuildingBlock.Application.Abstractions.Persistence;
using NovaCore.BuildingBlock.Application.Abstractions.Security;
using NovaCore.BuildingBlock.Application.Abstractions.Services;
using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.BuildingBlock.Domain.ValueObjects;

using ValidationException = NovaCore.BuildingBlock.Application.Exceptions.ValidationException;

namespace NovaCore.Accounts.UnitTests.Application.Features.Auth.Passwords;

public sealed class PasswordHandlersTests
{
    private readonly IAccountReadService _reads = Substitute.For<IAccountReadService>();
    private readonly IAccountWriteService _writes = Substitute.For<IAccountWriteService>();
    private readonly ISessionWriteService _sessions = Substitute.For<ISessionWriteService>();
    private readonly IPasswordResetCodes _codes = Substitute.For<IPasswordResetCodes>();
    private readonly IEmailVerificationService _verification = Substitute.For<IEmailVerificationService>();
    private readonly IPasswordService _passwords = Substitute.For<IPasswordService>();
    private readonly IAuthAttemptGuard _guard = Substitute.For<IAuthAttemptGuard>();
    private readonly ICurrentUserService _currentUser = Substitute.For<ICurrentUserService>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly Account _account;

    public PasswordHandlersTests()
    {
        _account = Account.Create(
            Guid.CreateVersion7(),
            "jane",
            Email.Create("jane@mail.com"),
            "hash");
        _account.ConfirmEmail();

        _reads
            .FindByLoginAsync("jane", Arg.Any<CancellationToken>())
            .Returns(_account);
        _reads
            .FindByIdAsync(_account.Id, Arg.Any<CancellationToken>())
            .Returns(_account);
        _verification.NewCode().Returns("123456");
        _verification
            .HashCode(Arg.Any<string>())
            .Returns(x => "hash-" + x.Arg<string>());
        _passwords.Hash("new-password").Returns("new-hash");
        _currentUser.GetUserId().Returns(_account.Id);
        _unitOfWork
            .ExecuteTransactionAsync(
                Arg.Any<Func<Task>>(),
                Arg.Any<Func<Task>?>(),
                Arg.Any<CancellationToken>())
            .Returns(async call =>
            {
                await call.ArgAt<Func<Task>>(0)();
                return true;
            });
    }

    private ForgotPasswordHandler ForgotHandler() => new(
        _reads,
        _codes,
        _verification,
        _guard,
        Microsoft.Extensions.Options.Options.Create(new AuthSettings()));

    private ResetPasswordHandler ResetHandler() => new(
        _reads,
        _writes,
        _sessions,
        _codes,
        _verification,
        _passwords,
        _guard,
        _unitOfWork);

    private ChangePasswordHandler ChangeHandler() => new(
        _currentUser,
        _reads,
        _writes,
        _sessions,
        _passwords,
        _guard,
        _unitOfWork);

    [Fact]
    public async Task Forgot_KnownAccount_StoresTheCodeAndSendsIt()
    {
        await ForgotHandler().Handle(new ForgotPasswordCommand("Jane"));

        await _codes.Received(1).StoreAsync(
            _account.Id,
            "hash-123456",
            Arg.Any<TimeSpan>(),
            Arg.Any<CancellationToken>());
        await _verification
            .Received(1)
            .SendAsync(
                "jane@mail.com",
                "123456",
                Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Forgot_UnknownAccount_SendsNothing()
    {
        _reads
            .FindByLoginAsync("ghost", Arg.Any<CancellationToken>())
            .Returns((Account?)null);

        await ForgotHandler().Handle(new ForgotPasswordCommand("ghost"));

        await _verification
            .DidNotReceiveWithAnyArgs()
            .SendAsync(default!, default!, default);
    }

    [Fact]
    public async Task Forgot_StartsTheResendWaitBeforeLookingUpTheAccount()
    {
        await ForgotHandler().Handle(new ForgotPasswordCommand("jane"));

        await _guard
            .Received(1)
            .StartResendAsync(
                AuthCodePurpose.PasswordReset,
                "jane",
                Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Reset_RightCode_ChangesPasswordAndRevokesSessions()
    {
        _codes
            .TryConsumeAsync(
                _account.Id,
                "hash-123456",
                Arg.Any<CancellationToken>())
            .Returns(true);

        await ResetHandler()
            .Handle(new ResetPasswordCommand(
                "jane",
                "123456",
                "new-password"));

        await _writes
            .Received(1)
            .ChangePasswordAsync(
                _account.Id,
                "new-hash",
                Arg.Any<CancellationToken>());
        await _sessions
            .Received(1)
            .RevokeAllAsync(
                _account.Id,
                RevocationReason.PasswordChanged,
                Arg.Any<CancellationToken>());
        await _guard
            .Received(1)
            .ResetCodeAsync(
                AuthCodePurpose.PasswordReset,
                "jane",
                Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Reset_WrongCode_CountsTheFailureAndThrows()
    {
        await Should.ThrowAsync<ValidationException>(() => ResetHandler()
            .Handle(
                new ResetPasswordCommand(
                    "jane",
                    "000000",
                    "new-password")));

        await _guard
            .Received(1)
            .RegisterCodeFailureAsync(
                AuthCodePurpose.PasswordReset,
                "jane",
                Arg.Any<CancellationToken>());
        await _writes
            .DidNotReceiveWithAnyArgs()
            .ChangePasswordAsync(
                default,
                default!,
                default);
    }

    [Fact]
    public async Task Reset_UnknownAccount_CountsTheFailureAndThrows()
    {
        _reads
            .FindByLoginAsync("ghost", Arg.Any<CancellationToken>())
            .Returns((Account?)null);

        await Should.ThrowAsync<ValidationException>(() => ResetHandler()
            .Handle(
                new ResetPasswordCommand(
                    "ghost",
                    "123456",
                    "new-password")));

        await _guard
            .Received(1)
            .RegisterCodeFailureAsync(
                AuthCodePurpose.PasswordReset,
                "ghost",
                Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Change_WrongCurrentPassword_CountsTheFailureAndThrows()
    {
        _passwords.Verify("hash", "wrong").Returns(false);

        await Should.ThrowAsync<UnauthorizedException>(() => ChangeHandler()
            .Handle(new ChangePasswordCommand("wrong", "new-password")));

        await _guard
            .Received(1)
            .RegisterLoginFailureAsync(
                _account.Id.ToString(),
                Arg.Any<CancellationToken>());
        await _writes
            .DidNotReceiveWithAnyArgs()
            .ChangePasswordAsync(
                default,
                default!,
                default);
    }

    [Fact]
    public async Task Change_RightCurrentPassword_ChangesAndRevokesSessions()
    {
        _passwords.Verify("hash", "secret").Returns(true);

        await ChangeHandler()
            .Handle(new ChangePasswordCommand("secret", "new-password"));

        await _writes
            .Received(1)
            .ChangePasswordAsync(
                _account.Id,
                "new-hash",
                Arg.Any<CancellationToken>());
        await _sessions
            .Received(1)
            .RevokeAllAsync(
                _account.Id,
                RevocationReason.PasswordChanged,
                Arg.Any<CancellationToken>());
    }

    [Fact]
    public void ChangePasswordValidator_SamePassword_Fails()
    {
        var result = new ChangePasswordValidator().Validate(
            new ChangePasswordCommand("same-password", "same-password"));

        result.IsValid.ShouldBeFalse();
    }
}
