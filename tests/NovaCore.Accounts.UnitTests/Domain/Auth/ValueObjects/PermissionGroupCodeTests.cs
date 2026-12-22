using NovaCore.Accounts.Domain.Auth.ValueObjects;

namespace NovaCore.Accounts.UnitTests.Domain.Auth.ValueObjects;

public sealed class PermissionGroupCodeTests
{
    [Theory]
    [InlineData("inventory-stock", true)]
    [InlineData("account", true)]
    [InlineData("Chat-Support", true)]
    [InlineData("inventory_stock", false)]
    [InlineData("-stock", false)]
    [InlineData("1stock", false)]
    public void IsValid_ChecksKebabCase(
        string value,
        bool expected)
        => PermissionGroupCode.IsValid(value).ShouldBe(expected);

    [Fact]
    public void Create_NormalizesToLowercase()
        => PermissionGroupCode.Create(" Chat-Support ").Value.ShouldBe("chat-support");
}
