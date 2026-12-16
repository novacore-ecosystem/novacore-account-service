using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.Accounts.Application.Features.Auth.Accounts.Queries.CheckEmailExists;
using NovaCore.Accounts.Application.Features.Auth.Accounts.Queries.GetUserRoles;

namespace NovaCore.Accounts.UnitTests.Application.Features.Auth.Accounts;

public sealed class AccountQueriesTests
{
    private readonly IAccountReadService _accounts = Substitute.For<IAccountReadService>();

    [Fact]
    public async Task GetUserRoles_ReturnsRoleCodes()
    {
        var id = Guid.NewGuid();
        _accounts
            .GetRoleCodesAsync(id, Arg.Any<CancellationToken>())
            .Returns(["admin", "user"]);

        var result = await new GetUserRolesHandler(_accounts).Handle(
            new GetUserRolesQuery(id));

        result.ShouldBe(["admin", "user"]);
    }

    [Fact]
    public async Task CheckEmailExists_ReturnsOwnerId()
    {
        var id = Guid.NewGuid();
        _accounts
            .FindIdByEmailAsync("jane@mail.com", Arg.Any<CancellationToken>())
            .Returns(id);

        var result = await new CheckEmailExistsHandler(_accounts).Handle(
            new CheckEmailExistsQuery("jane@mail.com"));

        result.ShouldBe(id);
    }
}
