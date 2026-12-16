using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.Accounts.Application.Abstractions.Persistence.Users;
using NovaCore.Accounts.Application.Features.Users.DTOs;
using NovaCore.Accounts.Application.Features.Users.Queries.SearchUsers;
using NovaCore.Accounts.Domain.Users.Enums;

namespace NovaCore.Accounts.UnitTests.Application.Features.Users;

public sealed class SearchUsersHandlerTests
{
    private readonly IUserReadService _userReads = Substitute.For<IUserReadService>();
    private readonly IAccountReadService _accountReads = Substitute.For<IAccountReadService>();

    [Fact]
    public async Task Handle_SecondPage_SkipsPreviousPagesAndFillsEmails()
    {
        var id = Guid.NewGuid();
        var found = new UserSearchResult(
            [new UserListItemDto(
                id,
                "jane",
                "Jane Doe",
                UserStatus.Active,
                null)],
            11);
        _userReads
            .SearchAsync(
                "jane",
                10,
                10,
                Arg.Any<CancellationToken>())
            .Returns(found);
        _accountReads
            .GetEmailsAsync(Arg.Any<Guid[]>(), Arg.Any<CancellationToken>())
            .Returns(new Dictionary<Guid, string>
            {
                [id] = "jane@x.com",
            });
        var handler = new SearchUsersHandler(_userReads, _accountReads);

        var query = new SearchUsersQuery(" jane ", 2, 10);
        var result = await handler.Handle(query, CancellationToken.None);

        result.Total.ShouldBe(11);
        result.Items.Single().Email.ShouldBe("jane@x.com");
    }
}
