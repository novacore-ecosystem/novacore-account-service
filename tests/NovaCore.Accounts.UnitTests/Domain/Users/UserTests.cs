using NovaCore.Accounts.Domain.Users;
using NovaCore.Accounts.Domain.Users.Enums;

namespace NovaCore.Accounts.UnitTests.Domain.Users;

public sealed class UserTests
{
    private static User CreateUser() => User.Create(
        Guid.CreateVersion7(),
        "jane",
        "Jane",
        UserType.Customer);

    [Fact]
    public void SetPrimaryContact_ClearsOtherPrimaryOfSameChannel()
    {
        var user = CreateUser();
        var first = user.AddContact(ContactType.Email, "a@x.com", isPrimary: true);
        var second = user.AddContact(ContactType.Email, "b@x.com");

        user.SetPrimaryContact(second.Id);

        first.IsPrimary.ShouldBeFalse();
        second.IsPrimary.ShouldBeTrue();
    }

    [Fact]
    public void ChangeContactValue_DropsVerification()
    {
        var user = CreateUser();
        var contact = user.AddContact(ContactType.Phone, "0900000000");
        user.VerifyContact(contact.Id);

        user.ChangeContactValue(contact.Id, "0911111111");

        contact.IsVerified.ShouldBeFalse();
    }

    [Fact]
    public void SetAvatar_RaisesVersionOnEveryReplacement()
    {
        var user = CreateUser();

        user.SetAvatar(Guid.CreateVersion7());
        user.SetAvatar(Guid.CreateVersion7());

        user.Avatar!.Version.ShouldBe(2);
    }

    [Fact]
    public void RequestVerification_WhilePending_Throws()
    {
        var user = CreateUser();
        user.RequestVerification(VerificationType.Email);

        Should.Throw<Exception>(() => user.RequestVerification(VerificationType.Email));
    }

    [Fact]
    public void MarkDeleted_SetsDeletedState()
    {
        var user = CreateUser();

        user.MarkDeleted();

        user.IsDeleted.ShouldBeTrue();
        user.Status.ShouldBe(UserStatus.Deleted);
    }
}
