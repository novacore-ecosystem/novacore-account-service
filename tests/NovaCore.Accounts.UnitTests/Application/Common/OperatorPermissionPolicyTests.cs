using NovaCore.Accounts.Application.Common;

namespace NovaCore.Accounts.UnitTests.Application.Common;

public sealed class OperatorPermissionPolicyTests
{
    [Theory]
    [InlineData("tenant-service:tenants:view")]
    [InlineData("tenant-service:tenants:manage")]
    [InlineData("tenant-service:apps:manage")]
    [InlineData("chat-service:dead-letters:view")]
    [InlineData("inventory-service:dead-letters:manage")]
    public void Includes_PlatformKeys_ReturnsTrue(string key)
        => OperatorPermissionPolicy.Includes(key).ShouldBeTrue();

    [Theory]
    [InlineData("content-service:contents:manage")]
    [InlineData("chat-service:supports:serve")]
    [InlineData("account-service:users:manage")]
    [InlineData("system:root")]
    public void Includes_TenantDataKeys_ReturnsFalse(string key)
        => OperatorPermissionPolicy.Includes(key).ShouldBeFalse();
}
