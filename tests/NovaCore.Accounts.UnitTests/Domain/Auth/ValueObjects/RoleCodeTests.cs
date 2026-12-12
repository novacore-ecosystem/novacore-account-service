using NovaCore.Accounts.Domain.Auth.ValueObjects;

namespace NovaCore.Accounts.UnitTests.Domain.Auth.ValueObjects;

public sealed class RoleCodeTests
{
    [Theory]
    [InlineData("warehouse_manager", true)]
    [InlineData("Admin", true)]
    [InlineData("1admin", false)]
    [InlineData("shop-owner", false)]
    public void IsValid_ChecksSnakeCase(
        string value,
        bool expected)
        => RoleCode.IsValid(value).ShouldBe(expected);

    [Fact]
    public void Create_NormalizesToLowercase()
        => RoleCode.Create(" Admin ").Value.ShouldBe("admin");
}
