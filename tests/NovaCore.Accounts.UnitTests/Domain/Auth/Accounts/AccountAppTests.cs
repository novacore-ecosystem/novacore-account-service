using NovaCore.Accounts.Domain.Auth.Accounts;
using NovaCore.Accounts.Domain.Auth.Enums;
using NovaCore.BuildingBlock.Domain.Metadata;

namespace NovaCore.Accounts.UnitTests.Domain.Auth.Accounts;

public sealed class AccountAppTests
{
    private static AccountApp CreatePending(DateTime? expiresAt = null) => AccountApp.CreatePending(
        Guid.CreateVersion7(),
        Guid.CreateVersion7(),
        null,
        "pw",
        "code",
        expiresAt ?? DateTime.UtcNow.AddMinutes(10));

    [Fact]
    public void CreateActive_CanSignInWithoutOwnPassword()
    {
        var link = AccountApp.CreateActive(Guid.CreateVersion7(), Guid.CreateVersion7());

        link.CanSignIn().ShouldBeTrue();
        link.PasswordHash.ShouldBeNull();
        link.ActivatedAt.ShouldNotBeNull();
    }

    [Fact]
    public void CreatePending_CannotSignIn()
    {
        var link = CreatePending();

        link.CanSignIn().ShouldBeFalse();
        link.VerificationCodeHash.ShouldBe("code");
    }

    [Fact]
    public void TryConfirm_RightCode_Activates()
    {
        var link = CreatePending();

        link.TryConfirm("code", 5).ShouldBeTrue();

        link.CanSignIn().ShouldBeTrue();
        link.VerificationCodeHash.ShouldBeNull();
    }

    [Fact]
    public void TryConfirm_WrongCode_CountsFailure()
    {
        var link = CreatePending();

        link.TryConfirm("other", 5).ShouldBeFalse();

        link.VerificationFailedCount.ShouldBe(1);
        link.CanSignIn().ShouldBeFalse();
    }

    [Fact]
    public void TryConfirm_AfterMaxFailures_RejectsRightCode()
    {
        var link = CreatePending();

        link.TryConfirm("x", 2);
        link.TryConfirm("x", 2);

        link.TryConfirm("code", 2).ShouldBeFalse();
    }

    [Fact]
    public void TryConfirm_Expired_Rejects()
    {
        var link = CreatePending(DateTime.UtcNow.AddMinutes(-1));

        link.TryConfirm("code", 5).ShouldBeFalse();
    }

    [Fact]
    public void Resend_ResetsFailuresAndCode()
    {
        var link = CreatePending();
        link.TryConfirm("x", 5);

        link.Resend("new", DateTime.UtcNow.AddMinutes(10));

        link.VerificationFailedCount.ShouldBe(0);
        link.VerificationCodeHash.ShouldBe("new");
    }

    [Fact]
    public void CanResend_WithinInterval_IsFalse()
        => CreatePending().CanResend(TimeSpan.FromMinutes(1)).ShouldBeFalse();

    [Fact]
    public void Resend_OnActiveLink_Throws()
    {
        var link = AccountApp.CreateActive(Guid.CreateVersion7(), Guid.CreateVersion7());

        Should.Throw<Exception>(() => link.Resend("c", DateTime.UtcNow.AddMinutes(1)));
    }

    [Fact]
    public void DisableThenEnable_RestoresSignIn()
    {
        var link = AccountApp.CreateActive(Guid.CreateVersion7(), Guid.CreateVersion7());

        link.Disable();
        link.CanSignIn().ShouldBeFalse();
        link.Enable();

        link.Status.ShouldBe(AccountAppStatus.Active);
    }

    [Fact]
    public void ClearPassword_FallsBackToAccountPassword()
    {
        var link = AccountApp.CreateActive(Guid.CreateVersion7(), Guid.CreateVersion7(), null, "pw");

        link.ClearPassword();

        link.PasswordHash.ShouldBeNull();
    }

    [Fact]
    public void Metadata_RoundTripKeepsUnknownKeys()
    {
        var metadata = MetadataBase.FromJson<AccountAppMetadata>("{\"theme\":\"dark\"}");

        MetadataBase.FromJson<AccountAppMetadata>(metadata.ToJson()).ToDictionary().ShouldContainKey("theme");
    }
}
