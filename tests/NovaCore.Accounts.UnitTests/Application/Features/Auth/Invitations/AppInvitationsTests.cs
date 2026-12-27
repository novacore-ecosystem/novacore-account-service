using NovaCore.Accounts.Application.Features.Auth.Invitations;

namespace NovaCore.Accounts.UnitTests.Application.Features.Auth.Invitations;

public sealed class AppInvitationsTests
{
    private readonly IAccountAppReadService _reads = Substitute.For<IAccountAppReadService>();
    private readonly IAccountAppWriteService _writes = Substitute.For<IAccountAppWriteService>();
    private readonly Guid _accountId = Guid.CreateVersion7();
    private readonly Guid _appId = Guid.CreateVersion7();
    private readonly DateTime _expiresAt = DateTime.UtcNow.AddDays(1);

    private AppInvitations Invitations() => new(_reads, _writes);

    [Fact]
    public async Task LinkAsync_NoLink_StagesAWaitingLinkWithoutPassword()
    {
        var count = await Invitations().LinkAsync(
            _accountId,
            [_appId],
            "hash",
            _expiresAt);

        count.ShouldBe(1);
        await _writes.Received(1).AddAsync(
            Arg.Is<AccountApp>(x => x!.AppId == _appId
                && x.PasswordHash == null
                && !x.CanSignIn()),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task LinkAsync_ActiveLink_CountsNothing()
    {
        var link = AccountApp.CreateActive(_accountId, _appId);
        _reads.FindAsync(_accountId, _appId, Arg.Any<CancellationToken>()).Returns(link);

        var count = await Invitations().LinkAsync(
            _accountId,
            [_appId],
            "hash",
            _expiresAt);

        count.ShouldBe(0);
        await _writes.DidNotReceive().AddAsync(Arg.Any<AccountApp>(), Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("app-password")]
    public void TryAccept_RightToken_ActivatesWithTheChosenPassword(string? passwordHash)
    {
        var link = AccountApp.CreateInvited(
            _accountId,
            _appId,
            "hash",
            _expiresAt);

        var isAccepted = link.TryAccept("hash", passwordHash);

        isAccepted.ShouldBeTrue();
        link.CanSignIn().ShouldBeTrue();
        link.PasswordHash.ShouldBe(passwordHash);
    }

    [Fact]
    public void TryAccept_WrongToken_StaysWaiting()
    {
        var link = AccountApp.CreateInvited(
            _accountId,
            _appId,
            "hash",
            _expiresAt);

        var isAccepted = link.TryAccept("other", "app-password");

        isAccepted.ShouldBeFalse();
        link.CanSignIn().ShouldBeFalse();
        link.PasswordHash.ShouldBeNull();
    }
}
