using System.Security.Claims;

using NovaCore.Accounts.Application.Abstractions.Security;
using NovaCore.Accounts.Application.Abstractions.Settings;
using NovaCore.Accounts.Infrastructure.Security;
using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.BuildingBlock.SharedKernel.Constants;

namespace NovaCore.Accounts.UnitTests.Infrastructure.Security;

public sealed class TokenVersionValidatorTests
{
    private readonly ITokenVersionService _versions = Substitute.For<ITokenVersionService>();
    private readonly ICurrentApp _app = Substitute.For<ICurrentApp>();
    private readonly Guid _accountId = Guid.NewGuid();
    private readonly Guid _appId = Guid.NewGuid();
    private readonly TokenVersionValidator _validator;

    public TokenVersionValidatorTests()
    {
        _validator = new TokenVersionValidator(_versions, _app);
        _app.GetAppIdAsync(Arg.Any<CancellationToken>()).Returns(_appId);
        _versions
            .CurrentAsync(_accountId, Arg.Any<CancellationToken>())
            .Returns(new TokenVersions(_appId, 5, 3, 2));
    }

    private ClaimsPrincipal User(
        int auth,
        int tenant = 5,
        int scope = 3,
        Guid? app = null,
        bool inTenant = true)
    {
        List<Claim> claims =
        [
            new(ClaimTypes.NameIdentifier, _accountId.ToString()),
            new(TokenClaimTypes.AuthVersion, auth.ToString()),
            new(TokenClaimTypes.AppId, (app ?? _appId).ToString()),
        ];
        if (inTenant)
        {
            claims.Add(new(AppClaimTypes.TenantId, Guid.NewGuid().ToString()));
            claims.Add(new(TokenClaimTypes.TenantConfigVersion, tenant.ToString()));
            claims.Add(new(TokenClaimTypes.AppScopeVersion, scope.ToString()));
        }

        return new ClaimsPrincipal(new ClaimsIdentity(claims, "test"));
    }

    [Fact]
    public async Task CurrentToken_Passes()
    {
        await _validator.EnsureCurrentAsync(User(auth: 2));
    }

    [Fact]
    public async Task NewerThanCached_Passes()
    {
        await _validator.EnsureCurrentAsync(User(auth: 3, tenant: 6, scope: 4));
    }

    [Theory]
    [InlineData(1, 5, 3)]
    [InlineData(2, 4, 3)]
    [InlineData(2, 5, 2)]
    public async Task OlderVersion_IsRejected(int auth, int tenant, int scope)
    {
        await Should.ThrowAsync<UnauthorizedException>(
            () => _validator.EnsureCurrentAsync(User(auth, tenant, scope)));
    }

    [Fact]
    public async Task TokenWithoutVersionClaims_IsRejected()
    {
        var user = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, _accountId.ToString())],
            "test"));

        await Should.ThrowAsync<UnauthorizedException>(
            () => _validator.EnsureCurrentAsync(user));
    }

    [Fact]
    public async Task TokenOfAnotherApp_IsRejected()
    {
        await Should.ThrowAsync<UnauthorizedException>(
            () => _validator.EnsureCurrentAsync(User(auth: 2, app: Guid.NewGuid())));
    }

    [Fact]
    public async Task HostToken_IgnoresTenantAndScopeVersions()
    {
        await _validator.EnsureCurrentAsync(User(auth: 2, tenant: 0, scope: 0, inTenant: false));
    }
}
