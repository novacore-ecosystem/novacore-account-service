using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Permissions;
using NovaCore.Accounts.Application.Abstractions.Settings;
using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Roles;
using NovaCore.Accounts.Application.Common.Permissions;
using NovaCore.Accounts.Application.Features.Auth.Roles.Commands.CreateRole;
using NovaCore.Accounts.Application.Features.Auth.Roles.Commands.DeleteRole;
using NovaCore.Accounts.Application.Features.Auth.Roles.Commands.SetRoleDefault;
using NovaCore.Accounts.Application.Features.Auth.Roles.Commands.SetRolePermissions;
using NovaCore.Accounts.Application.Features.Auth.Roles.Commands.SetRoleStatic;
using NovaCore.Accounts.Application.Features.Auth.Roles.Commands.TranslateRole;
using NovaCore.Accounts.Application.Features.Auth.Roles.Commands.UpdateRole;
using NovaCore.Accounts.Application.Features.Auth.Roles.DTOs;
using NovaCore.Accounts.Application.Features.Auth.Roles.Queries.GetRole;
using NovaCore.Accounts.Application.Features.Auth.Roles.Queries.ListPermissions;
using NovaCore.Accounts.Application.Features.Auth.Roles.Queries.ListRoles;
using NovaCore.Accounts.Domain.Auth.Roles;
using NovaCore.Accounts.Domain.Auth.ValueObjects;

namespace NovaCore.Accounts.UnitTests.Application.Features.Auth.Roles;

public sealed class RoleHandlersTests
{
    private readonly IRoleReadService _reads = Substitute.For<IRoleReadService>();
    private readonly IRoleWriteService _writes = Substitute.For<IRoleWriteService>();
    private readonly IPrivilegeGuard _guard = Substitute.For<IPrivilegeGuard>();
    private readonly IProtectedSubjects _protected = Substitute.For<IProtectedSubjects>();
    private readonly ICurrentApp _app = Substitute.For<ICurrentApp>();

    private SetRolePermissionsHandler CreateSetPermissionsHandler() => new(
        _reads,
        _writes,
        _guard,
        _protected);

    [Fact]
    public async Task CreateRole_ExistingCode_ThrowsConflict()
    {
        _reads
            .FindIdByCodeAsync("editor", Arg.Any<CancellationToken>())
            .Returns(Guid.NewGuid());
        var handler = new CreateRoleHandler(
            _reads,
            _writes,
            _guard,
            _app);

        await Should.ThrowAsync<ConflictException>(() => handler.Handle(
            new CreateRoleCommand(
                "editor",
                "Editor",
                null)));
    }

    [Fact]
    public async Task CreateRole_BelongsToTheAppOfTheRequest()
    {
        var appId = Guid.NewGuid();
        _app.GetAppIdAsync(Arg.Any<CancellationToken>()).Returns(appId);
        var handler = new CreateRoleHandler(
            _reads,
            _writes,
            _guard,
            _app);

        await handler.Handle(
            new CreateRoleCommand(
                "editor",
                "Editor",
                null,
                IsDefault: true));

        await _writes.Received(1).AddAsync(
            Arg.Is<Role>(x => x!.AppId == appId && x.IsDefault && !x.IsPublic),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CreateRole_PlainRole_NeedsNoSpecialPermission()
    {
        var handler = new CreateRoleHandler(
            _reads,
            _writes,
            _guard,
            _app);

        var id = await handler.Handle(
            new CreateRoleCommand(
                "editor",
                "Editor",
                "Edits content"));

        _guard.DidNotReceiveWithAnyArgs().EnsureHolds(default!);
        _guard.DidNotReceiveWithAnyArgs().EnsureRoot(default!);
        await _writes.Received(1).AddAsync(
            Arg.Is<Role>(x => x!.Id == id && x.Code.Value == "editor" && !x.IsDefault && !x.IsStatic),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CreateRole_Default_RequiresSetDefaultPermission()
    {
        var handler = new CreateRoleHandler(
            _reads,
            _writes,
            _guard,
            _app);

        await handler.Handle(
            new CreateRoleCommand(
                "editor",
                "Editor",
                null,
                IsDefault: true));

        _guard.Received(1).EnsureHolds(AccountsPermissions.Role.SetDefault);
    }

    [Fact]
    public async Task CreateRole_Static_RequiresRoot_AndStopsWhenRefused()
    {
        _guard
            .When(x => x.EnsureRoot(Arg.Any<string>()))
            .Do(_ => throw new ForbiddenException("no"));
        var handler = new CreateRoleHandler(
            _reads,
            _writes,
            _guard,
            _app);

        await Should.ThrowAsync<ForbiddenException>(() => handler.Handle(
            new CreateRoleCommand(
                "editor",
                "Editor",
                null,
                IsStatic: true)));

        await _writes.DidNotReceiveWithAnyArgs().AddAsync(default!, default);
    }

    [Fact]
    public async Task UpdateRole_ChecksTheRoleThenRenames()
    {
        var id = Guid.NewGuid();

        await new UpdateRoleHandler(_writes, _guard).Handle(
            new UpdateRoleCommand(id, "New", "Text"));

        await _guard
            .Received(1)
            .EnsureCanChangeRoleAsync(id, Arg.Any<CancellationToken>());
        await _writes
            .Received(1)
            .RenameAsync(
                id,
                "New",
                "Text",
                Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task TranslateRole_PassesTheLanguage()
    {
        var id = Guid.NewGuid();

        await new TranslateRoleHandler(_writes).Handle(
            new TranslateRoleCommand(
                id,
                "vi",
                "Biên tập viên",
                null));

        await _writes.Received(1).TranslateAsync(
            id,
            Arg.Is<LanguageCode>(x => x!.Value == "vi"),
            "Biên tập viên",
            null,
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DeleteRole_ChecksGuardThenDeletes()
    {
        var id = Guid.NewGuid();
        _reads
            .FindDefaultIdsAsync(Arg.Any<CancellationToken>())
            .Returns([Guid.NewGuid()]);

        await new DeleteRoleHandler(
            _reads,
            _writes,
            _guard).Handle(new DeleteRoleCommand(id));

        await _guard
            .Received(1)
            .EnsureRoleDeletableAsync(id, Arg.Any<CancellationToken>());
        await _writes.Received(1).DeleteAsync(id, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DeleteRole_LastDefault_ThrowsConflict()
    {
        var id = Guid.NewGuid();
        _reads.FindDefaultIdsAsync(Arg.Any<CancellationToken>()).Returns([id]);

        await Should.ThrowAsync<ConflictException>(() => new DeleteRoleHandler(
            _reads,
            _writes,
            _guard).Handle(new DeleteRoleCommand(id)));

        await _writes.DidNotReceiveWithAnyArgs().DeleteAsync(default, default);
    }

    [Fact]
    public async Task SetRoleDefault_RequiresPermission_AndSwitchesFlag()
    {
        var id = Guid.NewGuid();
        _reads.FindDefaultIdsAsync(Arg.Any<CancellationToken>()).Returns([]);
        var handler = new SetRoleDefaultHandler(
            _reads,
            _writes,
            _guard);

        await handler.Handle(new SetRoleDefaultCommand(id, true));

        _guard.Received(1).EnsureHolds(AccountsPermissions.Role.SetDefault);
        await _writes
            .Received(1)
            .SetDefaultAsync(
                id,
                true,
                Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SetRoleDefault_TurningOffTheLastDefault_ThrowsConflict()
    {
        var id = Guid.NewGuid();
        _reads.FindDefaultIdsAsync(Arg.Any<CancellationToken>()).Returns([id]);
        var handler = new SetRoleDefaultHandler(
            _reads,
            _writes,
            _guard);

        await Should.ThrowAsync<ConflictException>(() => handler.Handle(
            new SetRoleDefaultCommand(id, false)));
    }

    [Fact]
    public async Task SetRoleStatic_RequiresRoot_AndRefreshesProtectedLists()
    {
        var id = Guid.NewGuid();

        await new SetRoleStaticHandler(
            _writes,
            _guard,
            _protected).Handle(new SetRoleStaticCommand(id, true));

        _guard.Received(1).EnsureRoot(Arg.Any<string>());
        await _writes
            .Received(1)
            .SetStaticAsync(
                id,
                true,
                Arg.Any<CancellationToken>());
        await _protected.Received(1).RefreshAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SetRolePermissions_PassesDistinctKeys_AndChecksOnlyNewOnes()
    {
        var id = Guid.NewGuid();
        _reads
            .GetDetailAsync(id, Arg.Any<CancellationToken>())
            .Returns(
                new RoleDetailDto(
                    id,
                    "editor",
                    "Editor",
                    null,
                    false,
                    false,
                    ["a-service:items:view"],
                    []));

        await CreateSetPermissionsHandler()
            .Handle(
                new SetRolePermissionsCommand(
                    id,
                    ["a-service:items:view", "a-service:items:view", "b-service:items:view"]));

        await _guard
            .Received(1)
            .EnsureCanGrantAsync(
                Arg.Is<IReadOnlyCollection<string>>(x => x!.Count == 1 && x.Contains("b-service:items:view")),
                Arg.Any<CancellationToken>());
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
        _reads
            .GetDetailAsync(id, Arg.Any<CancellationToken>())
            .Returns(
                new RoleDetailDto(
                    id,
                    "editor",
                    "Editor",
                    null,
                    false,
                    false,
                    [],
                    []));
        _guard
            .EnsureCanGrantAsync(Arg.Any<IReadOnlyCollection<string>>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromException(new ForbiddenException("no")));

        await Should.ThrowAsync<ForbiddenException>(() => CreateSetPermissionsHandler()
            .Handle(new SetRolePermissionsCommand(id, ["x-service:items:manage"])));

        await _writes
            .DidNotReceiveWithAnyArgs()
            .ReplacePermissionsAsync(
                default,
                default!,
                default);
    }

    [Fact]
    public async Task GetRole_Missing_ThrowsNotFound()
    {
        var handler = new GetRoleHandler(_reads);

        await Should.ThrowAsync<NotFoundException>(() => handler.Handle(
            new GetRoleQuery(Guid.NewGuid())));
    }

    [Fact]
    public async Task ListRoles_ReturnsReadResult()
    {
        RoleDto[] roles = [new(
            Guid.NewGuid(),
            "user",
            "User",
            null,
            true,
            true)];
        _reads.ListAsync(Arg.Any<CancellationToken>()).Returns(roles);

        var result = await new ListRolesHandler(_reads).Handle(new ListRolesQuery());

        result.ShouldBe(roles);
    }

    [Fact]
    public async Task ListPermissions_ReturnsReadResult()
    {
        var permissions = Substitute.For<IPermissionReadService>();
        PermissionDto[] items = [new(
            "account-service:roles:view",
            "role",
            "Active")];
        permissions.ListAsync(Arg.Any<CancellationToken>()).Returns(items);

        var result = await new ListPermissionsHandler(permissions).Handle(
            new ListPermissionsQuery());

        result.ShouldBe(items);
    }
}
