using NovaCore.Accounts.Domain.Auth.Accounts;
using NovaCore.Accounts.Domain.Auth.Enums;
using NovaCore.BuildingBlock.Domain.ValueObjects;

namespace NovaCore.Accounts.UnitTests.Domain.Auth.Accounts;

public sealed class AccountEmailVerificationTests
{
    private static readonly DateTime _now = new(2026, 12, 12, 8, 0, 0, DateTimeKind.Utc);

    private static Account CreateAccount(AccountStatus status = AccountStatus.Active) => Account.Create(
        Guid.CreateVersion7(),
        "user",
        Email.Create("user@novacore.local"),
        "hash",
        status);

    [Fact]
    public void TryConfirmEmail_MatchingCode_ConfirmsAndClearsCode()
    {
        var account = CreateAccount();
        account.IssueEmailVerification("code", _now.AddMinutes(10), _now);

        account.TryConfirmEmail("code", 3, _now.AddMinutes(1)).ShouldBeTrue();

        account.EmailConfirmed.ShouldBeTrue();
        account.EmailVerificationCodeHash.ShouldBeNull();
    }

    [Fact]
    public void TryConfirmEmail_WrongCode_CountsFailureUntilLimit()
    {
        var account = CreateAccount();
        account.IssueEmailVerification("code", _now.AddMinutes(10), _now);

        account.TryConfirmEmail("bad", 2, _now).ShouldBeFalse();
        account.TryConfirmEmail("bad", 2, _now).ShouldBeFalse();
        account.TryConfirmEmail("code", 2, _now).ShouldBeFalse();

        account.EmailConfirmed.ShouldBeFalse();
    }

    [Fact]
    public void TryConfirmEmail_ExpiredCode_Fails()
    {
        var account = CreateAccount();
        account.IssueEmailVerification("code", _now.AddMinutes(10), _now);

        account.TryConfirmEmail("code", 3, _now.AddMinutes(11)).ShouldBeFalse();
    }

    [Fact]
    public void CanSendEmailVerification_RespectsMinInterval()
    {
        var account = CreateAccount();
        account.IssueEmailVerification("code", _now.AddMinutes(10), _now);

        account.CanSendEmailVerification(TimeSpan.FromMinutes(1), _now.AddSeconds(30)).ShouldBeFalse();
        account.CanSendEmailVerification(TimeSpan.FromMinutes(1), _now.AddMinutes(2)).ShouldBeTrue();
    }

    [Fact]
    public void Approve_PendingAccount_BecomesActive()
    {
        var account = CreateAccount(AccountStatus.PendingApproval);

        account.CanSignIn().ShouldBeFalse();
        account.Approve();

        account.CanSignIn().ShouldBeTrue();
    }

    [Fact]
    public void TryConfirmEmailChange_MatchingCode_AppliesPendingEmail()
    {
        var account = CreateAccount();
        account.ConfirmEmail();
        account.RequestEmailChange(Email.Create("New@Mail.com"), "code", _now.AddMinutes(10), _now);

        account.TryConfirmEmailChange("code", 3, _now.AddMinutes(1)).ShouldBeTrue();

        account.Email.Value.ShouldBe("new@mail.com");
        account.PendingEmail.ShouldBeNull();
    }

    [Fact]
    public void TryConfirmEmailChange_WrongCode_KeepsCurrentEmail()
    {
        var account = CreateAccount();
        account.ConfirmEmail();
        account.RequestEmailChange(Email.Create("new@mail.com"), "code", _now.AddMinutes(10), _now);

        account.TryConfirmEmailChange("bad", 3, _now).ShouldBeFalse();

        account.Email.Value.ShouldBe("user@novacore.local");
        account.PendingEmail.ShouldNotBeNull();
    }
}
