using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.Accounts.Application.Abstractions.Persistence.Users;
using NovaCore.Accounts.Application.Features.Users.DTOs;
using NovaCore.Accounts.Application.Features.Users.Queries.GetUsersByIds;
using NovaCore.Accounts.Domain.Users.Enums;

namespace NovaCore.Accounts.UnitTests.Application.Features.Users;

public sealed class GetUsersByIdsHandlerTests
{
    [Fact]
    public async Task Handle_ReturnsOneItemPerId_MarkingMissingOnes()
    {
        var found = Guid.CreateVersion7();
        var missing = Guid.CreateVersion7();
        var users = Substitute.For<IUserReadService>();
        var accounts = Substitute.For<IAccountReadService>();
        users
            .GetDetailsAsync(Arg.Any<Guid[]>(), Arg.Any<CancellationToken>())
            .Returns(
            [
                new UserDetailDto(
                    found,
                    "jane",
                    "Jane Doe",
                    UserStatus.Active,
                    UserType.Customer,
                    "Jane",
                    null,
                    "Doe",
                    null,
                    Gender.Unknown,
                    null,
                    null,
                    null,
                    null,
                    null,
                    null,
                    null,
                    null,
                    false,
                    null),
            ]);
        accounts
            .GetEmailsAsync(Arg.Any<Guid[]>(), Arg.Any<CancellationToken>())
            .Returns(new Dictionary<Guid, string>
            {
                [found] = "jane@mail.com",
            });
        accounts
            .GetRoleCodesAsync(found, Arg.Any<CancellationToken>())
            .Returns(["user"]);
        var handler = new GetUsersByIdsHandler(users, accounts);

        var result = await handler.Handle(
            new GetUsersByIdsQuery([found, missing, found]));

        result.Length.ShouldBe(2);
        result[0].Found.ShouldBeTrue();
        result[0].Email.ShouldBe("jane@mail.com");
        result[0].Roles.ShouldBe(["user"]);
        result[1].Found.ShouldBeFalse();
        result[1].Id.ShouldBe(missing);
    }
}
