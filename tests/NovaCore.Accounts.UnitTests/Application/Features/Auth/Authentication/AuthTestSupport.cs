using Microsoft.Extensions.Options;


namespace NovaCore.Accounts.UnitTests.Application.Features.Auth.Authentication;

internal static class AuthTestSupport
{
    internal static readonly AuthSettings Settings = new()
    {
        RefreshTokenLifetime = TimeSpan.FromDays(1),
        LoginMaxFailures = 3,
    };

    internal static IOptions<AuthSettings> Options() => Microsoft.Extensions.Options.Options.Create(Settings);

    internal static Account CreateAccount()
    {
        var account = Account.Create(
            Guid.CreateVersion7(),
            "root",
            Email.Create("root@novacore.local"),
            "hash");
        account.ConfirmEmail();

        return account;
    }

    internal static ITokenVersionService CreateVersions()
    {
        var versions = Substitute.For<ITokenVersionService>();
        versions
            .ForAccountAsync(Arg.Any<Account>(), Arg.Any<CancellationToken>())
            .Returns(new TokenVersions(null, 0, 0, 1));

        return versions;
    }

    internal static IAccessTokenIssuer CreateIssuer()
    {
        var issuer = Substitute.For<IAccessTokenIssuer>();
        issuer
            .Issue(
                Arg.Any<Account>(),
                Arg.Any<IReadOnlyCollection<string>>(),
                Arg.Any<TokenVersions>())
            .Returns(
                new AccessToken(
                    "access",
                    Guid.CreateVersion7(),
                    DateTime.UtcNow.AddMinutes(10)));

        return issuer;
    }

    internal static IRefreshTokenFactory CreateFactory()
    {
        var factory = Substitute.For<IRefreshTokenFactory>();
        factory
            .Create()
            .Returns(new RefreshTokenValue("refresh", "refresh-hash"));
        factory
            .Hash(Arg.Any<string>())
            .Returns(x => "hash-of-" + x.Arg<string>());

        return factory;
    }
}
