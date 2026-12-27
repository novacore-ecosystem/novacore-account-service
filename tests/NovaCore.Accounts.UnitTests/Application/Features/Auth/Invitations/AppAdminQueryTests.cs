using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Roles;
using NovaCore.Accounts.Application.Features.Auth.Accounts.DTOs;
using NovaCore.Accounts.Application.Features.Auth.Invitations.DTOs;
using NovaCore.Accounts.Application.Features.Auth.Invitations.Queries.CheckAdminEmail;
using NovaCore.Accounts.Application.Features.Auth.Invitations.Queries.ListAppAdmins;
using NovaCore.Accounts.Domain.Auth.Constants;

namespace NovaCore.Accounts.UnitTests.Application.Features.Auth.Invitations;

public sealed class AppAdminQueryTests
{
    private readonly IAccountReadService _reads = Substitute.For<IAccountReadService>();
    private readonly IRoleReadService _roles = Substitute.For<IRoleReadService>();
    private readonly Guid _appId = Guid.CreateVersion7();
    private readonly Guid _roleId = Guid.CreateVersion7();

    private Task<AdminEmailState> Check()
        => new CheckAdminEmailHandler(_reads, _roles)
            .Handle(new CheckAdminEmailQuery(_appId, "Admin@Mail.com"));

    private void GivenAccount(
        AccountStatus status,
        params RoleRefDto[] roles)
    {
        var account = Account.Create(
            Guid.CreateVersion7(),
            "admin@mail.com",
            Email.Create("admin@mail.com"),
            "password-hash",
            status);
        _roles
            .FindIdByCodeAsync(_appId, StaticRoleCodes.SystemAdmin, Arg.Any<CancellationToken>())
            .Returns(_roleId);
        _reads
            .ExistsAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(true);
        _reads
            .FindByLoginAsync("admin@mail.com", Arg.Any<CancellationToken>())
            .Returns(account);
        _reads
            .GetRolesAsync(account.Id, Arg.Any<CancellationToken>())
            .Returns(roles);
    }

    private RoleRefDto AdminRole()
        => new(_roleId, StaticRoleCodes.SystemAdmin, "System administrator");

    [Fact]
    public async Task Check_UnknownEmail_IsAvailable()
        => (await Check()).ShouldBe(AdminEmailState.Available);

    [Fact]
    public async Task Check_AccountWithoutTheRole_IsTaken()
    {
        GivenAccount(AccountStatus.Active);

        (await Check()).ShouldBe(AdminEmailState.Taken);
    }

    [Fact]
    public async Task Check_PendingAdmin_IsInvited()
    {
        GivenAccount(AccountStatus.Invited, AdminRole());

        (await Check()).ShouldBe(AdminEmailState.Invited);
    }

    [Fact]
    public async Task Check_ActiveAdmin_IsAdmin()
    {
        GivenAccount(AccountStatus.Active, AdminRole());

        (await Check()).ShouldBe(AdminEmailState.Admin);
    }

    [Fact]
    public async Task List_RolesNotSeeded_IsEmpty()
    {
        var handler = new ListAppAdminsHandler(_reads, _roles);

        var admins = await handler.Handle(new ListAppAdminsQuery(_appId));

        admins.ShouldBeEmpty();
    }
}
