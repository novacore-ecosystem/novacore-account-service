using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Roles;
using NovaCore.Accounts.Application.Abstractions.Persistence.Members;
using NovaCore.Accounts.Application.Features.Auth.Roles.DTOs;
using NovaCore.Accounts.Application.Features.Members.Commands.ChangeMemberRoles;
using NovaCore.Accounts.Application.Features.Members.Commands.SetMemberDisabled;
using NovaCore.Accounts.Application.Features.Members.DTOs;
using NovaCore.Accounts.Application.Features.Members.Queries.GetMember;

namespace NovaCore.Accounts.UnitTests.Application.Features.Members;

public sealed class MemberHandlersTests
{
    private readonly IAccountReadService _accounts = Substitute.For<IAccountReadService>();
    private readonly IAccountWriteService _writes = Substitute.For<IAccountWriteService>();
    private readonly IRoleReadService _roles = Substitute.For<IRoleReadService>();
    private readonly IMemberReadService _members = Substitute.For<IMemberReadService>();
    private readonly IPrivilegeGuard _privileges = Substitute.For<IPrivilegeGuard>();
    private readonly Account _account = Account.Create(
        Guid.CreateVersion7(),
        "mina",
        Email.Create("mina@mail.com"),
        "hash");

    public MemberHandlersTests() => _accounts
        .FindByIdAsync(_account.Id, Arg.Any<CancellationToken>())
        .Returns(_account);

    [Fact]
    public async Task GetMember_Missing_ThrowsNotFound()
    {
        var handler = new GetMemberHandler(_members);

        await Should.ThrowAsync<NotFoundException>(() => handler.Handle(new GetMemberQuery(Guid.NewGuid())));
    }

    [Fact]
    public async Task SetDisabled_ChecksTheTargetThenWrites()
    {
        var handler = new SetMemberDisabledHandler(_accounts, _writes, _privileges);

        await handler.Handle(new SetMemberDisabledCommand(_account.Id, true));

        await _privileges.Received(1).EnsureCanModifyAccountAsync(_account.Id, Arg.Any<CancellationToken>());
        await _writes.Received(1).SetDisabledAsync(_account.Id, true, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SetDisabled_ProtectedTarget_WritesNothing()
    {
        _privileges
            .EnsureCanModifyAccountAsync(_account.Id, Arg.Any<CancellationToken>())
            .Returns(Task.FromException(new ForbiddenException("no")));
        var handler = new SetMemberDisabledHandler(_accounts, _writes, _privileges);

        await Should.ThrowAsync<ForbiddenException>(() => handler.Handle(new SetMemberDisabledCommand(_account.Id, true)));

        await _writes.DidNotReceive().SetDisabledAsync(
            Arg.Any<Guid>(),
            Arg.Any<bool>(),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ChangeRoles_GrantsOnlyWhatTheCallerMayGrant()
    {
        var roleId = Guid.CreateVersion7();
        _roles
            .GetDetailAsync(roleId, Arg.Any<CancellationToken>())
            .Returns(new RoleDetailDto(roleId, "editor", "Editor", null, false, false, ["a:b:view"], []));
        var handler = new ChangeMemberRolesHandler(_accounts, _writes, _roles, _privileges);

        await handler.Handle(new ChangeMemberRolesCommand(_account.Id, [roleId, roleId], []));

        await _privileges.Received(1).EnsureCanGrantAsync(
            Arg.Is<IReadOnlyCollection<string>>(x => x!.Contains("a:b:view")),
            Arg.Any<CancellationToken>());
        await _writes.Received(1).ChangeRolesAsync(
            _account.Id,
            Arg.Is<Guid[]>(x => x!.Length == 1),
            Arg.Any<Guid[]>(),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ChangeRoles_RoleBeyondTheCaller_WritesNothing()
    {
        var roleId = Guid.CreateVersion7();
        _roles
            .GetDetailAsync(roleId, Arg.Any<CancellationToken>())
            .Returns(new RoleDetailDto(roleId, "admin", "Admin", null, false, false, ["x:y:manage"], []));
        _privileges
            .EnsureCanGrantAsync(Arg.Any<IReadOnlyCollection<string>>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromException(new ForbiddenException("no")));
        var handler = new ChangeMemberRolesHandler(_accounts, _writes, _roles, _privileges);

        await Should.ThrowAsync<ForbiddenException>(() => handler.Handle(
            new ChangeMemberRolesCommand(_account.Id, [roleId], [])));

        await _writes.DidNotReceive().ChangeRolesAsync(
            Arg.Any<Guid>(),
            Arg.Any<Guid[]>(),
            Arg.Any<Guid[]>(),
            Arg.Any<CancellationToken>());
    }
}
