using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.Accounts.Application.Features.Auth.Authentication.Commands.Logout;
using NovaCore.Accounts.Domain.Auth.Enums;

namespace NovaCore.Accounts.UnitTests.Application.Features.Auth.Authentication;

public sealed class LogoutHandlerTests
{
    [Fact]
    public async Task Handle_RevokesTokenByHash()
    {
        var sessions = Substitute.For<ISessionWriteService>();
        var handler = new LogoutHandler(
            sessions,
            AuthTestSupport.CreateFactory());

        await handler.Handle(new LogoutCommand("token"));

        await sessions.Received(1).RevokeAsync(
            "hash-of-token",
            RevocationReason.UserLogout,
            Arg.Any<CancellationToken>());
    }
}
