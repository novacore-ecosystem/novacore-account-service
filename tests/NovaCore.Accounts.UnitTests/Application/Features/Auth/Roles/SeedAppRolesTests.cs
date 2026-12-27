using NovaCore.Accounts.Domain.Auth.ValueObjects;
using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Roles;
using NovaCore.Accounts.Application.Features.Auth.Roles.Commands.SeedAppRoles;
using NovaCore.Accounts.Domain.Auth.Constants;

namespace NovaCore.Accounts.UnitTests.Application.Features.Auth.Roles;

public sealed class SeedAppRolesTests
{
    [Fact]
    public async Task Handle_SeedsTheStandardRolesForTheApp()
    {
        var seeder = Substitute.For<IAppRoleSeeder>();
        var appId = Guid.NewGuid();

        await new SeedAppRolesHandler(seeder).Handle(new SeedAppRolesCommand(appId));

        await seeder.Received(1).SeedAsync(
            appId,
            StaticRoleSeeds.All,
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public void Seeds_AreSystemAdminAndTheDefaultUser()
    {
        var admin = StaticRoleSeeds.All.Single(x => x.Code == StaticRoleCodes.SystemAdmin);
        var user = StaticRoleSeeds.All.Single(x => x.Code == StaticRoleCodes.User);

        admin.IsDefault.ShouldBeFalse();
        admin.Permissions.ShouldNotBeEmpty();
        user.IsDefault.ShouldBeTrue();
        user.Permissions.ShouldBeEmpty();
    }

    [Fact]
    public void Seeds_HaveCodesTheRoleAccepts()
    {
        var codes = StaticRoleSeeds.All.Select(x => x.Code).ToArray();

        foreach (var code in codes)
            RoleCode.Create(code).Value.ShouldBe(code);
    }
}
