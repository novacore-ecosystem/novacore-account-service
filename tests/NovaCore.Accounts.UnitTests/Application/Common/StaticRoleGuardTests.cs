using NovaCore.Accounts.Application.Common.Security;
using PlatformPermissions = NovaCore.BuildingBlock.SharedKernel.Constants.Permissions;

namespace NovaCore.Accounts.UnitTests.Application.Common;

public sealed class StaticRoleGuardTests
{
    private readonly ICurrentUserService _currentUser = Substitute.For<ICurrentUserService>();
    private readonly IProtectedSubjects _protected = Substitute.For<IProtectedSubjects>();
    private readonly PrivilegeGuard _guard;
    private readonly Guid _actorId = Guid.NewGuid();
    private readonly Guid _roleId = Guid.NewGuid();

    public StaticRoleGuardTests()
    {
        _guard = new PrivilegeGuard(
            _currentUser,
            _protected,
            Substitute.For<ITenantPermissionScope>());
        _currentUser.GetUserId().Returns(_actorId);
        _currentUser.GetPermissions().Returns(new HashSet<string>());
    }

    private void ActAsRoot()
        => _currentUser.GetPermissions().Returns(new HashSet<string> { PlatformPermissions.Root });

    [Fact]
    public async Task ChangeRole_SystemAdminRole_NobodyMay()
    {
        _protected.IsSystemAdminRoleAsync(_roleId, Arg.Any<CancellationToken>()).Returns(true);

        await Should.ThrowAsync<ForbiddenException>(() => _guard.EnsureCanChangeRoleAsync(_roleId));
    }

    [Fact]
    public async Task ChangeRole_SystemAdminRole_RootIsRefused()
    {
        _protected.IsSystemAdminRoleAsync(_roleId, Arg.Any<CancellationToken>()).Returns(true);
        _protected.IsStaticRoleAsync(_roleId, Arg.Any<CancellationToken>()).Returns(true);
        ActAsRoot();

        await Should.ThrowAsync<ForbiddenException>(() => _guard.EnsureCanChangeRoleAsync(_roleId));
    }

    [Fact]
    public async Task ChangeRole_StaticRole_NeedsASystemAdmin()
    {
        _protected.IsStaticRoleAsync(_roleId, Arg.Any<CancellationToken>()).Returns(true);

        await Should.ThrowAsync<ForbiddenException>(() => _guard.EnsureCanChangeRoleAsync(_roleId));

        _protected.HoldsSystemAdminAsync(_actorId, Arg.Any<CancellationToken>()).Returns(true);

        await Should.NotThrowAsync(() => _guard.EnsureCanChangeRoleAsync(_roleId));
    }

    [Fact]
    public async Task ChangeRole_OrdinaryRole_NeedsNothingExtra()
    {
        await Should.NotThrowAsync(() => _guard.EnsureCanChangeRoleAsync(_roleId));
    }

    [Fact]
    public async Task AssignRoles_SystemAdminRole_NeedsRoot()
    {
        _protected.IsSystemAdminRoleAsync(_roleId, Arg.Any<CancellationToken>()).Returns(true);

        await Should.ThrowAsync<ForbiddenException>(() => _guard.EnsureCanAssignRolesAsync([_roleId]));

        ActAsRoot();

        await Should.NotThrowAsync(() => _guard.EnsureCanAssignRolesAsync([_roleId]));
    }

    [Fact]
    public async Task ModifyAccount_SystemAdminHolder_NeedsRoot()
    {
        var targetId = Guid.NewGuid();
        _protected.HoldsSystemAdminAsync(targetId, Arg.Any<CancellationToken>()).Returns(true);

        await Should.ThrowAsync<ForbiddenException>(() => _guard.EnsureCanModifyAccountAsync(targetId));

        ActAsRoot();

        await Should.NotThrowAsync(() => _guard.EnsureCanModifyAccountAsync(targetId));
    }
}
