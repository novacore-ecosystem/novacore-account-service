using NovaCore.Accounts.Application.Common.Security;

namespace NovaCore.Accounts.UnitTests.Application.Common;

public sealed class PrivilegeGuardTests
{
    private readonly ICurrentUserService _currentUser = Substitute.For<ICurrentUserService>();
    private readonly IProtectedSubjects _protected = Substitute.For<IProtectedSubjects>();
    private readonly ITenantPermissionScope _scope = Substitute.For<ITenantPermissionScope>();
    private readonly PrivilegeGuard _guard;

    public PrivilegeGuardTests()
    {
        _scope
            .FindOutsideAsync(Arg.Any<IReadOnlyCollection<string>>(), Arg.Any<CancellationToken>())
            .Returns([]);
        _guard = new PrivilegeGuard(
            _currentUser,
            _protected,
            _scope);
    }

    [Fact]
    public async Task EnsureCanGrant_HoldingEverything_Passes()
    {
        _currentUser
            .GetPermissions()
            .Returns(new HashSet<string> { "account-service:roles:manage", "account-service:users:view" });

        await Should.NotThrowAsync(() => _guard.EnsureCanGrantAsync(["account-service:users:view"]));
    }

    [Fact]
    public async Task EnsureCanGrant_MissingOne_ThrowsForbidden()
    {
        _currentUser
            .GetPermissions()
            .Returns(new HashSet<string> { "account-service:roles:manage" });

        await Should.ThrowAsync<ForbiddenException>(() => _guard.EnsureCanGrantAsync([
            "account-service:users:view",
            "account-service:roles:manage",
        ]));
    }

    [Fact]
    public async Task EnsureCanGrant_Root_MayGrantAnything()
    {
        _currentUser
            .GetPermissions()
            .Returns(new HashSet<string> { "system:root" });

        await Should.NotThrowAsync(() => _guard.EnsureCanGrantAsync(["any-service:things:manage"]));
    }

    [Fact]
    public async Task EnsureCanGrant_OutsideTenantScope_ThrowsForbidden()
    {
        _currentUser
            .GetPermissions()
            .Returns(new HashSet<string> { "account-service:users:view" });
        _scope
            .FindOutsideAsync(Arg.Any<IReadOnlyCollection<string>>(), Arg.Any<CancellationToken>())
            .Returns(["account-service:users:view"]);

        await Should.ThrowAsync<ForbiddenException>(() => _guard.EnsureCanGrantAsync(["account-service:users:view"]));
    }

    [Fact]
    public async Task EnsureCanModifyAccount_Self_ThrowsForbidden()
    {
        var id = Guid.NewGuid();
        _currentUser.GetUserId().Returns(id);

        await Should.ThrowAsync<ForbiddenException>(() => _guard.EnsureCanModifyAccountAsync(id));
    }

    [Fact]
    public async Task EnsureCanModifyAccount_RootTarget_ThrowsForbidden()
    {
        var target = Guid.NewGuid();
        _currentUser.GetUserId().Returns(Guid.NewGuid());
        _protected
            .IsRootAsync(target, Arg.Any<CancellationToken>())
            .Returns(true);

        await Should.ThrowAsync<ForbiddenException>(() => _guard.EnsureCanModifyAccountAsync(target));
    }

    [Fact]
    public async Task EnsureCanModifyAccount_OrdinaryTarget_Passes()
    {
        _currentUser.GetUserId().Returns(Guid.NewGuid());

        await Should.NotThrowAsync(() => _guard.EnsureCanModifyAccountAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task EnsureRoleDeletable_StaticRoleByNonRoot_ThrowsForbidden()
    {
        var id = Guid.NewGuid();
        _protected
            .IsStaticRoleAsync(id, Arg.Any<CancellationToken>())
            .Returns(true);
        _currentUser
            .GetPermissions()
            .Returns(new HashSet<string> { "account-service:roles:manage" });

        await Should.ThrowAsync<ForbiddenException>(() => _guard.EnsureRoleDeletableAsync(id));
    }

    [Fact]
    public async Task EnsureRoleDeletable_StaticRoleByRoot_Passes()
    {
        var id = Guid.NewGuid();
        _protected
            .IsStaticRoleAsync(id, Arg.Any<CancellationToken>())
            .Returns(true);
        _currentUser
            .GetPermissions()
            .Returns(new HashSet<string> { "system:root" });

        await Should.NotThrowAsync(() => _guard.EnsureRoleDeletableAsync(id));
    }

    [Fact]
    public void EnsureHolds_MissingPermission_ThrowsForbidden()
    {
        _currentUser
            .GetPermissions()
            .Returns(new HashSet<string> { "account-service:roles:manage" });

        Should.Throw<ForbiddenException>(() => _guard.EnsureHolds("account-service:roles:set-default"));
    }

    [Fact]
    public void EnsureRoot_NonRoot_ThrowsForbidden()
    {
        _currentUser
            .GetPermissions()
            .Returns(new HashSet<string> { "account-service:roles:manage" });

        Should.Throw<ForbiddenException>(() => _guard.EnsureRoot("do it"));
    }
}
