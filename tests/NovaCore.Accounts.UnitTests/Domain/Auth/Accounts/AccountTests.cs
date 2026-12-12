using NovaCore.Accounts.Domain.Auth.Accounts;
using NovaCore.Accounts.Domain.Auth.Enums;
using NovaCore.BuildingBlock.Domain.ValueObjects;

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
    public void RegisterFailedLogin_AtLimit_LocksAccount()
    {
        var account = CreateAccount();

        account.RegisterFailedLogin(2);
        account.CanSignIn().ShouldBeTrue();
        account.RegisterFailedLogin(2);

        account.Status.ShouldBe(AccountStatus.Locked);
    }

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

        account.Roles.Select(x => x.RoleId).ShouldBe([kept, added], ignoreOrder: true);
    }

    [Fact]
    public void AssignPosition_HeldTwice_Throws()
    {
        var account = CreateAccount();
        var positionId = Guid.CreateVersion7();
        account.AssignPosition(positionId);

        Should.Throw<Exception>(() => account.AssignPosition(positionId));
    }
}
