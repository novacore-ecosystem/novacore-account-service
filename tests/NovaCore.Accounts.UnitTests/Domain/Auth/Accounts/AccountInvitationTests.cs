namespace NovaCore.Accounts.UnitTests.Domain.Auth.Accounts;

public sealed class AccountInvitationTests
{
    private static readonly DateTime _now = new(
        2026,
        12,
        26,
        8,
        0,
        0,
        DateTimeKind.Utc);

    private static Account CreateInvited()
    {
        var account = Account.Create(
            Guid.CreateVersion7(),
            "mina@novacore.local",
            Email.Create("mina@novacore.local"),
            "unusable",
            AccountStatus.Invited);
        account.IssueEmailVerification("code-hash", _now.AddDays(7));

        return account;
    }

    [Fact]
    public void TryAcceptInvitation_RightCode_SetsPasswordAndActivates()
    {
        var account = CreateInvited();

        var accepted = account.TryAcceptInvitation("code-hash", "new-hash", _now);

        accepted.ShouldBeTrue();
        account.Status.ShouldBe(AccountStatus.Active);
        account.PasswordHash.ShouldBe("new-hash");
        account.EmailConfirmed.ShouldBeTrue();
        account.EmailVerificationCodeHash.ShouldBeNull();
    }

    [Fact]
    public void TryAcceptInvitation_WrongCodeOrExpired_ChangesNothing()
    {
        var account = CreateInvited();

        var wrong = account.TryAcceptInvitation("other", "new-hash", _now);
        var expired = account.TryAcceptInvitation("code-hash", "new-hash", _now.AddDays(8));

        wrong.ShouldBeFalse();
        expired.ShouldBeFalse();
        account.Status.ShouldBe(AccountStatus.Invited);
        account.PasswordHash.ShouldBe("unusable");
    }

    [Fact]
    public void TryAcceptInvitation_AccountThatWasNotInvited_IsRejected()
    {
        var account = Account.Create(
            Guid.CreateVersion7(),
            "user",
            Email.Create("user@novacore.local"),
            "hash");
        account.IssueEmailVerification("code-hash", _now.AddDays(7));

        var accepted = account.TryAcceptInvitation("code-hash", "new-hash", _now);

        accepted.ShouldBeFalse();
        account.PasswordHash.ShouldBe("hash");
    }

    [Fact]
    public void CanSignIn_InvitedAccount_IsFalse()
    {
        CreateInvited().CanSignIn().ShouldBeFalse();
    }
}
