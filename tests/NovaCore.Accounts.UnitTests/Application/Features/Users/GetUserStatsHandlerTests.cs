using NovaCore.Accounts.Application.Features.Users.DTOs;
using NovaCore.Accounts.Application.Features.Users.Queries.GetUserStats;

namespace NovaCore.Accounts.UnitTests.Application.Features.Users;

public sealed class GetUserStatsHandlerTests
{
    [Fact]
    public async Task Handle_ReturnsTheCountsOfTheReadService()
    {
        var stats = new UserStatsDto(10, 6, 1, 1, 1, 1);
        var users = Substitute.For<IUserReadService>();
        users.GetStatsAsync(Arg.Any<CancellationToken>()).Returns(stats);
        var handler = new GetUserStatsHandler(users);

        var result = await handler.Handle(new GetUserStatsQuery());

        result.ShouldBe(stats);
    }
}
