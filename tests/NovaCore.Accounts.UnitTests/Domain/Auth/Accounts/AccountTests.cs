namespace NovaCore.Accounts.UnitTests.Domain.Auth.Accounts;

public sealed class AccountTests
{
    private static Account CreateAccount() => Account.Create(
        Guid.CreateVersion7(),
        " Root ",
        Email.Create("root@novacore.local"),
        "hash");

    [Fact]
    public void Create_NormalizesUsername()
        => CreateAccount().Username.ShouldBe("root");

    [Fact]
    public void ChangePassword_KeepsOldHashInHistory()
    {
        var account = CreateAccount();

        account.ChangePassword("new-hash");

        account.PasswordHash.ShouldBe("new-hash");
        account.PasswordHistories.Single().PasswordHash.ShouldBe("hash");
    }

    [Fact]
    public void ReplaceRoles_AddsAndRemovesToMatchWanted()
    {
        var account = CreateAccount();
        var kept = Guid.CreateVersion7();
        var removed = Guid.CreateVersion7();
        var added = Guid.CreateVersion7();
        account.ReplaceRoles([kept, removed]);

        account.ReplaceRoles([kept, added]);

        account.Roles
            .Select(x => x.RoleId)
            .ShouldBe([kept, added], ignoreOrder: true);
    }

    [Fact]
    public void Disable_ThenEnable_RestoresSignIn()
    {
        var account = Account.Create(Guid.CreateVersion7(), "user", Email.Create("user@novacore.local"), "hash");

        account.Disable();
        account.CanSignIn().ShouldBeFalse();
        account.Enable();

        account.CanSignIn().ShouldBeTrue();
    }

    [Fact]
    public void Disable_InvitedAccount_Throws()
    {
        var account = Account.Create(
            Guid.CreateVersion7(),
            "user",
            Email.Create("user@novacore.local"),
            "hash",
            AccountStatus.Invited);

        Should.Throw<Exception>(() => account.Disable());
    }
}
