using NovaCore.Accounts.Application.Abstractions.Caching;
using NovaCore.Accounts.Application.Abstractions.Persistence.Users;
using NovaCore.Accounts.Application.Features.Users.Commands.RemoveAvatar;
using NovaCore.Accounts.Application.Features.Users.Commands.UpdateAvatar;
using NovaCore.Accounts.Application.Features.Users.DTOs;
using NovaCore.Accounts.Application.Features.Users.Queries.SuggestUsers;
using NovaCore.BuildingBlock.Application.Abstractions.Services;
using NovaCore.BuildingBlock.Application.Exceptions;

namespace NovaCore.Accounts.UnitTests.Application.Features.Users;

public sealed class AvatarAndSuggestionTests
{
    private readonly ICurrentUserService _currentUser = Substitute.For<ICurrentUserService>();
    private readonly IUserWriteService _writes = Substitute.For<IUserWriteService>();
    private readonly IUserReadService _reads = Substitute.For<IUserReadService>();
    private readonly IAccountSnapshotCache _snapshots = Substitute.For<IAccountSnapshotCache>();

    [Fact]
    public async Task UpdateAvatar_NotSignedIn_ThrowsUnauthorized()
    {
        _currentUser.GetUserId().Returns((Guid?)null);
        var handler = new UpdateAvatarHandler(
            _currentUser,
            _writes,
            _snapshots);

        await Should.ThrowAsync<UnauthorizedException>(() => handler.Handle(
            new UpdateAvatarCommand(Guid.NewGuid(), null)));
    }

    [Fact]
    public async Task UpdateAvatar_Valid_StoresMediaAndInvalidatesSnapshot()
    {
        var id = Guid.CreateVersion7();
        var mediaId = Guid.CreateVersion7();
        _currentUser.GetUserId().Returns(id);
        var handler = new UpdateAvatarHandler(
            _currentUser,
            _writes,
            _snapshots);

        await handler.Handle(new UpdateAvatarCommand(mediaId, null));

        await _writes.Received(1).SetAvatarAsync(
            id,
            mediaId,
            null,
            Arg.Any<CancellationToken>());
        await _snapshots
            .Received(1)
            .InvalidateAsync(id, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task RemoveAvatar_Valid_RemovesAndInvalidatesSnapshot()
    {
        var id = Guid.CreateVersion7();
        _currentUser.GetUserId().Returns(id);
        var handler = new RemoveAvatarHandler(
            _currentUser,
            _writes,
            _snapshots);

        await handler.Handle(new RemoveAvatarCommand());

        await _writes
            .Received(1)
            .RemoveAvatarAsync(id, Arg.Any<CancellationToken>());
        await _snapshots
            .Received(1)
            .InvalidateAsync(id, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SuggestUsers_TrimsTheKeywordAndPassesTheFilters()
    {
        UserSuggestionDto[] items = [new(
            Guid.NewGuid(),
            "jane",
            "Jane",
            null)];
        _reads.SuggestAsync(
            "ja",
            Arg.Any<string[]>(),
            5,
            Arg.Any<CancellationToken>()).Returns(items);
        var handler = new SuggestUsersHandler(_reads);

        var result = await handler.Handle(
            new SuggestUsersQuery(" ja ", ["user"], 5));

        result.ShouldBe(items);
    }

    [Theory]
    [InlineData("j", 5)]
    [InlineData("jane", 0)]
    [InlineData("jane", 21)]
    public void SuggestUsersValidator_OutOfRange_Fails(
        string keyword,
        int limit)
    {
        var result = new SuggestUsersValidator().Validate(
            new SuggestUsersQuery(keyword, [], limit));

        result.IsValid.ShouldBeFalse();
    }
}
