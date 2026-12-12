using NovaCore.Accounts.Application.Abstractions.Caching;
using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Permissions;
using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Roles;
using NovaCore.Accounts.Application.Abstractions.Security;
using NovaCore.Accounts.Application.Features.Auth.Roles.Commands.CreateRole;
using NovaCore.Accounts.Application.Features.Auth.Roles.Commands.DeleteRole;
using NovaCore.Accounts.Application.Features.Auth.Roles.Commands.SetRolePermissions;
using NovaCore.Accounts.Application.Features.Auth.Roles.Commands.UpdateRole;
using NovaCore.Accounts.Application.Features.Auth.Roles.DTOs;
using NovaCore.Accounts.Application.Features.Auth.Roles.Queries.GetRole;
using NovaCore.Accounts.Application.Features.Auth.Roles.Queries.ListPermissions;
using NovaCore.Accounts.Application.Features.Auth.Roles.Queries.ListRoles;
using NovaCore.Accounts.Domain.Auth.Roles;
using NovaCore.Accounts.Domain.Auth.ValueObjects;
using NovaCore.BuildingBlock.Application.Exceptions;

namespace NovaCore.Accounts.UnitTests.Application.Features.Auth.Roles;

public sealed class RoleHandlersTests
{
    private readonly IRoleReadService _reads = Substitute.For<IRoleReadService>();
    private readonly IRoleWriteService _writes = Substitute.For<IRoleWriteService>();
    private readonly IPrivilegeGuard _guard = Substitute.For<IPrivilegeGuard>();
    private readonly IProtectedSubjects _protected = Substitute.For<IProtectedSubjects>();

    private SetRolePermissionsHandler CreateSetPermissionsHandler() => new(
        _reads,
        _writes,
        _guard,
        _protected);

    [Fact]
    public async Task CreateRole_ExistingCode_ThrowsConflict()
    {
        _reads.FindIdByCodeAsync("editor", Arg.Any<CancellationToken>()).Returns(Guid.NewGuid());
        var handler = new CreateRoleHandler(_reads, _writes);

        await Should.ThrowAsync<ConflictException>(() => handler.Handle(new CreateRoleCommand("editor", "Editor", null)));
    }

    [Fact]
    public async Task CreateRole_NewCode_AddsRoleAndReturnsId()
    {
        var handler = new CreateRoleHandler(_reads, _writes);

        var id = await handler.Handle(new CreateRoleCommand("editor", "Editor", "Edits content"));

        await _writes.Received(1).AddAsync(
            Arg.Is<Role>(x => x!.Id == id && x.Code.Value == "editor" && x.Name == "Editor"),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task UpdateRole_RenamesRole()
    {
        var role = Role.Create("Old", RoleCode.Create("editor"));
        _writes
            .UpdateAsync(role.Id, Arg.Do<Action<Role>>(change => change(role)), Arg.Any<CancellationToken>())
            .Returns(Task.CompletedTask);
        var handler = new UpdateRoleHandler(_writes, _guard);

        await handler.Handle(new UpdateRoleCommand(role.Id, "New", "Text"));

        role.Name.ShouldBe("New");
        role.Description.ShouldBe("Text");
    }

    [Fact]
    public async Task DeleteRole_Delegates()
    {
        var id = Guid.NewGuid();

        await new DeleteRoleHandler(_writes, _guard).Handle(new DeleteRoleCommand(id));

        await _writes.Received(1).DeleteAsync(id, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SetRolePermissions_PassesDistinctKeys_AndChecksOnlyNewOnes()
    {
        var id = Guid.NewGuid();
        _reads.GetDetailAsync(id, Arg.Any<CancellationToken>())
            .Returns(new RoleDetailDto(id, "editor", "Editor", null, false, false, false, ["a:view"]));

        await CreateSetPermissionsHandler().Handle(new SetRolePermissionsCommand(id, ["a:view", "a:view", "b:view"]));

        _guard.Received(1).EnsureCanGrant(Arg.Is<IReadOnlyCollection<string>>(x => x!.Count == 1 && x.Contains("b:view")));
        await _writes.Received(1).ReplacePermissionsAsync(
            id,
            Arg.Is<string[]>(x => x!.Length == 2),
            Arg.Any<CancellationToken>());
        await _protected.Received(1).RefreshAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SetRolePermissions_ExceedingCaller_DoesNotWrite()
    {
        var id = Guid.NewGuid();
        _reads.GetDetailAsync(id, Arg.Any<CancellationToken>())
            .Returns(new RoleDetailDto(id, "editor", "Editor", null, false, false, false, []));
        _guard.When(x => x.EnsureCanGrant(Arg.Any<IReadOnlyCollection<string>>())).Do(_ => throw new ForbiddenException("no"));

        await Should.ThrowAsync<ForbiddenException>(() => CreateSetPermissionsHandler().Handle(new SetRolePermissionsCommand(id, ["x:manage"])));

        await _writes.DidNotReceiveWithAnyArgs().ReplacePermissionsAsync(default, default!, default);
    }

    [Fact]
    public async Task UpdateRole_StaticRole_ChecksGuardFirst()
    {
        var id = Guid.NewGuid();
        _guard.When(x => x.EnsureRoleEditableAsync(id, Arg.Any<CancellationToken>())).Do(_ => throw new ForbiddenException("static"));

        await Should.ThrowAsync<ForbiddenException>(() => new UpdateRoleHandler(_writes, _guard).Handle(new UpdateRoleCommand(id, "N", null)));

        await _writes.DidNotReceiveWithAnyArgs().UpdateAsync(default, default!, default);
    }
    [Fact]
    public async Task GetRole_Missing_ThrowsNotFound()
    {
        var handler = new GetRoleHandler(_reads);

        await Should.ThrowAsync<NotFoundException>(() => handler.Handle(new GetRoleQuery(Guid.NewGuid())));
    }

    [Fact]
    public async Task ListRoles_ReturnsReadResult()
    {
        RoleDto[] roles = [new(Guid.NewGuid(), "user", "User", null, false, true, true)];
        _reads.ListAsync(Arg.Any<CancellationToken>()).Returns(roles);

        var result = await new ListRolesHandler(_reads).Handle(new ListRolesQuery());

        result.ShouldBe(roles);
    }

    [Fact]
    public async Task ListPermissions_ReturnsReadResult()
    {
        var permissions = Substitute.For<IPermissionReadService>();
        PermissionDto[] items = [new("role:view", "role", "Active")];
        permissions.ListAsync(Arg.Any<CancellationToken>()).Returns(items);

        var result = await new ListPermissionsHandler(permissions).Handle(new ListPermissionsQuery());

        result.ShouldBe(items);
    }
}
