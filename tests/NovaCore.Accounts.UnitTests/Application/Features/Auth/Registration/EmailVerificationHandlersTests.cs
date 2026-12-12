using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.Accounts.Application.Abstractions.Security;
using NovaCore.Accounts.Application.Abstractions.Verification;
using NovaCore.Accounts.Application.Features.Auth.Accounts.Commands.ApproveAccount;
using NovaCore.Accounts.Application.Features.Auth.Registration.Commands.ConfirmEmail;
using NovaCore.Accounts.Application.Features.Auth.Registration.Commands.ResendEmailVerification;
using NovaCore.Accounts.Domain.Auth.Accounts;
using NovaCore.Accounts.Domain.Auth.Enums;
using NovaCore.BuildingBlock.Domain.ValueObjects;

using ValidationException = NovaCore.BuildingBlock.Application.Exceptions.ValidationException;

namespace NovaCore.Accounts.UnitTests.Application.Features.Auth.Registration;

public sealed class EmailVerificationHandlersTests
{
    private readonly IAccountReadService _reads = Substitute.For<IAccountReadService>();
    private readonly IAccountWriteService _writes = Substitute.For<IAccountWriteService>();
    private readonly IEmailVerificationService _verification = Substitute.For<IEmailVerificationService>();
    private readonly Account _account = Account.Create(
        Guid.CreateVersion7(),
        "jane",
        Email.Create("jane@mail.com"),
        "hash");

    public EmailVerificationHandlersTests()
    {
        _verification.NewCode().Returns("123456");
        _verification.HashCode(Arg.Any<string>()).Returns(x => "hash-" + x.Arg<string>());
        _reads.FindByLoginAsync("jane", Arg.Any<CancellationToken>()).Returns(_account);
        _reads.FindByIdAsync(_account.Id, Arg.Any<CancellationToken>()).Returns(_account);
        _writes
            .UpdateAsync(_account.Id, Arg.Any<Action<Account>>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                call.ArgAt<Action<Account>>(1)(_account);
                return Task.CompletedTask;
            });
    }

    private ConfirmEmailHandler ConfirmHandler() => new(
        _reads,
        _writes,
        _verification,
        Microsoft.Extensions.Options.Options.Create(new AuthSettings()),
        TimeProvider.System);

    private ResendEmailVerificationHandler ResendHandler() => new(
        _reads,
        _writes,
        _verification,
        Microsoft.Extensions.Options.Options.Create(new AuthSettings()),
        TimeProvider.System);

    [Fact]
    public async Task Confirm_RightCode_ConfirmsEmail()
    {
        _account.IssueEmailVerification("hash-123456", DateTime.UtcNow.AddMinutes(5), DateTime.UtcNow);

        await ConfirmHandler().Handle(new ConfirmEmailCommand("jane", "123456"));

        _account.EmailConfirmed.ShouldBeTrue();
    }

    [Fact]
    public async Task Confirm_WrongCode_ThrowsValidation()
    {
        _account.IssueEmailVerification("hash-123456", DateTime.UtcNow.AddMinutes(5), DateTime.UtcNow);

        await Should.ThrowAsync<ValidationException>(() => ConfirmHandler().Handle(new ConfirmEmailCommand("jane", "000000")));
    }

    [Fact]
    public async Task Resend_UnknownAccount_DoesNothing()
    {
        _reads.FindByLoginAsync("ghost", Arg.Any<CancellationToken>()).Returns((Account?)null);

        await ResendHandler().Handle(new ResendEmailVerificationCommand("ghost"));

        await _verification.DidNotReceiveWithAnyArgs().SendAsync(default!, default!, default);
    }

    [Fact]
    public async Task Resend_Unverified_IssuesAndSendsNewCode()
    {
        await ResendHandler().Handle(new ResendEmailVerificationCommand("jane"));

        _account.EmailVerificationCodeHash.ShouldBe("hash-123456");
        await _verification.Received(1).SendAsync("jane@mail.com", "123456", Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Approve_PendingAccount_BecomesActive()
    {
        var pending = Account.Create(Guid.CreateVersion7(), "p", Email.Create("p@mail.com"), "hash", AccountStatus.PendingApproval);
        _reads.FindByIdAsync(pending.Id, Arg.Any<CancellationToken>()).Returns(pending);
        _writes
            .UpdateAsync(pending.Id, Arg.Any<Action<Account>>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                call.ArgAt<Action<Account>>(1)(pending);
                return Task.CompletedTask;
            });

        await new ApproveAccountHandler(_reads, _writes).Handle(new ApproveAccountCommand(pending.Id));

        pending.Status.ShouldBe(AccountStatus.Active);
    }
}
