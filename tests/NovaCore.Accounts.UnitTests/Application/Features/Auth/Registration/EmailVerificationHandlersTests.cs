using NSubstitute.ExceptionExtensions;

using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.Accounts.Application.Abstractions.Security;
using NovaCore.Accounts.Application.Abstractions.Verification;
using NovaCore.Accounts.Application.Features.Auth.Accounts.Commands.ApproveAccount;
using NovaCore.Accounts.Application.Features.Auth.Registration.Commands.ConfirmEmail;
using NovaCore.Accounts.Application.Features.Auth.Registration.Commands.ResendEmailVerification;
using NovaCore.Accounts.Domain.Auth.Accounts;
using NovaCore.Accounts.Domain.Auth.Enums;
using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.BuildingBlock.Domain.ValueObjects;

using ValidationException = NovaCore.BuildingBlock.Application.Exceptions.ValidationException;

namespace NovaCore.Accounts.UnitTests.Application.Features.Auth.Registration;

public sealed class EmailVerificationHandlersTests
{
    private readonly IAccountReadService _reads = Substitute.For<IAccountReadService>();
    private readonly IAccountWriteService _writes = Substitute.For<IAccountWriteService>();
    private readonly IEmailVerificationService _verification = Substitute.For<IEmailVerificationService>();
    private readonly IAuthAttemptGuard _guard = Substitute.For<IAuthAttemptGuard>();
    private readonly Account _account = Account.Create(
        Guid.CreateVersion7(),
        "jane",
        Email.Create("jane@mail.com"),
        "hash");

    public EmailVerificationHandlersTests()
    {
        _verification.NewCode().Returns("123456");
        _verification
            .HashCode(Arg.Any<string>())
            .Returns(x => "hash-" + x.Arg<string>());
        _reads
            .FindByLoginAsync("jane", Arg.Any<CancellationToken>())
            .Returns(_account);
        _reads
            .FindByIdAsync(_account.Id, Arg.Any<CancellationToken>())
            .Returns(_account);
    }

    private ConfirmEmailHandler ConfirmHandler() => new(
        _reads,
        _writes,
        _verification,
        _guard,
        TimeProvider.System);

    private ResendEmailVerificationHandler ResendHandler() => new(
        _reads,
        _writes,
        _verification,
        _guard,
        Microsoft.Extensions.Options.Options.Create(new AuthSettings()),
        TimeProvider.System);

    [Fact]
    public async Task Confirm_RightCode_AsksTheServiceToConfirm()
    {
        _writes
            .ConfirmEmailAsync(
                _account.Id,
                "hash-123456",
                Arg.Any<DateTime>(),
                Arg.Any<CancellationToken>())
            .Returns(true);

        await Should.NotThrowAsync(() => ConfirmHandler()
            .Handle(new ConfirmEmailCommand("jane", "123456")));
    }

    [Fact]
    public async Task Confirm_WrongCode_ThrowsValidation()
    {
        await Should.ThrowAsync<ValidationException>(() => ConfirmHandler()
            .Handle(new ConfirmEmailCommand("jane", "000000")));

        await _guard
            .Received(1)
            .RegisterCodeFailureAsync(
                AuthCodePurpose.EmailConfirmation,
                "jane",
                Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Confirm_CodeEntryPaused_ThrowsTooManyRequests()
    {
        _guard
            .EnsureCodeAllowedAsync(
                AuthCodePurpose.EmailConfirmation,
                "jane",
                Arg.Any<CancellationToken>())
            .ThrowsAsync(new TooManyRequestsException(TimeSpan.FromMinutes(1)));

        await Should.ThrowAsync<TooManyRequestsException>(() => ConfirmHandler()
            .Handle(new ConfirmEmailCommand("jane", "123456")));

        await _writes
            .DidNotReceiveWithAnyArgs()
            .ConfirmEmailAsync(
                default,
                default!,
                default,
                default);
    }

    [Fact]
    public async Task Resend_TooSoon_ThrowsTooManyRequestsWithoutSending()
    {
        _guard
            .StartResendAsync(
                AuthCodePurpose.EmailConfirmation,
                "jane",
                Arg.Any<CancellationToken>())
            .ThrowsAsync(
                new TooManyRequestsException(TimeSpan.FromSeconds(30)));

        await Should.ThrowAsync<TooManyRequestsException>(() => ResendHandler()
            .Handle(new ResendEmailVerificationCommand("jane")));

        await _verification
            .DidNotReceiveWithAnyArgs()
            .SendAsync(default!, default!, default);
    }

    [Fact]
    public async Task Resend_UnknownAccount_DoesNothing()
    {
        _reads
            .FindByLoginAsync("ghost", Arg.Any<CancellationToken>())
            .Returns((Account?)null);

        await ResendHandler()
            .Handle(new ResendEmailVerificationCommand("ghost"));

        await _verification
            .DidNotReceiveWithAnyArgs()
            .SendAsync(default!, default!, default);
    }

    [Fact]
    public async Task Resend_Unverified_IssuesAndSendsNewCode()
    {
        await ResendHandler()
            .Handle(new ResendEmailVerificationCommand("jane"));

        await _writes.Received(1).IssueEmailVerificationAsync(
            _account.Id,
            "hash-123456",
            Arg.Any<DateTime>(),
            Arg.Any<CancellationToken>());
        await _verification
            .Received(1)
            .SendAsync(
                "jane@mail.com",
                "123456",
                Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Approve_ExistingAccount_AsksTheServiceToApprove()
    {
        await new ApproveAccountHandler(
            _reads,
            _writes).Handle(new ApproveAccountCommand(_account.Id));

        await _writes
            .Received(1)
            .ApproveAsync(_account.Id, Arg.Any<CancellationToken>());
    }
}
