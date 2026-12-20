using NovaCore.Accounts.Application.Common;

namespace NovaCore.Accounts.UnitTests.Application.Common;

public sealed class OperatorPermissionPolicyTests
{
    [Theory]
    [InlineData("tenant:view")]
    [InlineData("tenant:manage")]
    [InlineData("app:manage")]
    [InlineData("chat-dead-letter:view")]
    [InlineData("inventory-dead-letter:manage")]
    public void Includes_PlatformKeys_ReturnsTrue(string key)
        => OperatorPermissionPolicy.Includes(key).ShouldBeTrue();

    [Theory]
    [InlineData("content:manage")]
    [InlineData("chat-support:serve")]
    [InlineData("user:manage")]
    [InlineData("system:root")]
    public void Includes_TenantDataKeys_ReturnsFalse(string key)
        => OperatorPermissionPolicy.Includes(key).ShouldBeFalse();
}
