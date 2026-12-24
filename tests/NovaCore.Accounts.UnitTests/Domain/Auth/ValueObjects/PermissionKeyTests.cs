using NovaCore.Accounts.Domain.Auth.ValueObjects;

namespace NovaCore.Accounts.UnitTests.Domain.Auth.ValueObjects;

public sealed class PermissionKeyTests
{
    [Theory]
    [InlineData("account-service:roles:manage")]
    [InlineData("identity-service:users:assign-role")]
    [InlineData("inventory-service:warehouses:zones:manage")]
    [InlineData("a-service:b:c:d:e")]
    [InlineData("order-service:full")]
    [InlineData("system:root")]
    public void Create_AcceptsTheStandardShape(string value)
        => PermissionKey.Create(value).Value.ShouldBe(value);

    [Theory]
    [InlineData("role:manage")]
    [InlineData("account-service:roles")]
    [InlineData("account_service:roles:manage")]
    [InlineData("account-service:roles:")]
    [InlineData("account-service::manage")]
    [InlineData("1service:roles:manage")]
    [InlineData("account-service:roles:*")]
    public void Create_RejectsOtherShapes(string value)
        => Should.Throw<Exception>(() => PermissionKey.Create(value));

    [Fact]
    public void Create_NormalizesToLowercase()
        => PermissionKey.Create(" Account-Service:Roles:Manage ").Value.ShouldBe("account-service:roles:manage");
}
