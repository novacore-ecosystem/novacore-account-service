namespace NovaCore.Accounts.UnitTests.Domain.Auth.Accounts;

public sealed class AccountAuthVersionTests
{
    private static Account CreateAccount() => Account.Create(
        Guid.CreateVersion7(),
        "root",
        Email.Create("root@novacore.local"),
        "hash");

    [Fact]
    public void NewAccount_StartsAtOne()
        => CreateAccount().AuthVersion.ShouldBe(1);

    [Fact]
    public void AssignRole_RaisesTheVersion()
    {
        var account = CreateAccount();

        account.AssignRole(Guid.NewGuid());

        account.AuthVersion.ShouldBe(2);
    }

    [Fact]
    public void RemoveRole_RaisesTheVersion_OnlyWhenTheRoleWasHeld()
    {
        var account = CreateAccount();
        var roleId = Guid.NewGuid();
        account.AssignRole(roleId);

        account.RemoveRole(Guid.NewGuid());
        account.RemoveRole(roleId);

        account.AuthVersion.ShouldBe(3);
    }

    [Fact]
    public void ReplaceRoles_RaisesTheVersion_OnlyWhenTheSetChanges()
    {
        var account = CreateAccount();
        var roleId = Guid.NewGuid();

        account.ReplaceRoles([roleId]);
        account.ReplaceRoles([roleId]);

        account.AuthVersion.ShouldBe(2);
    }

    [Fact]
    public void Disable_RaisesTheVersion()
    {
        var account = CreateAccount();

        account.Disable();

        account.AuthVersion.ShouldBe(2);
    }
}
