using System.IdentityModel.Tokens.Jwt;

using Microsoft.Extensions.Options;

using NovaCore.Accounts.Application.Abstractions.Security;
using NovaCore.Accounts.Infrastructure.Security.Jwt;
using NovaCore.BuildingBlock.MultiTenancy.Context;
using NovaCore.BuildingBlock.SharedKernel.Constants;

namespace NovaCore.Accounts.UnitTests.Infrastructure.Security;

public sealed class JwtAccessTokenIssuerTests
{
    private readonly ICurrentTenant _tenant = Substitute.For<ICurrentTenant>();
    private readonly JwtAccessTokenIssuer _issuer;
    private TokenVersions _versions = new(null, 0, 0, 1);

    public JwtAccessTokenIssuerTests()
    {
        var settings = new JwtSettings
        {
            SecretKey = new string('k', 40),
            Issuer = "issuer",
            Audience = "audience",
        };
        _issuer = new JwtAccessTokenIssuer(Options.Create(settings), _tenant);
    }

    [Fact]
    public void Issue_AddsTenantId_WhenATenantIsCurrent()
    {
        var tenantId = Guid.CreateVersion7();
        _tenant.Id.Returns(tenantId);

        var claims = ReadClaims();

        claims
            .Single(c => c.Type == AppClaimTypes.TenantId)
            .Value
            .ShouldBe(tenantId.ToString());
    }

    [Fact]
    public void Issue_OmitsTenantId_ForTheHost()
    {
        _tenant.Id.Returns((Guid?)null);

        ReadClaims().ShouldNotContain(c => c.Type == AppClaimTypes.TenantId);
    }

    [Fact]
    public void Issue_CarriesTheAuthVersion()
    {
        _versions = new TokenVersions(null, 0, 0, 7);

        ReadClaims().Single(c => c.Type == TokenClaimTypes.AuthVersion).Value.ShouldBe("7");
    }

    [Fact]
    public void Issue_InATenantOnAnApp_CarriesTenantAppAndScopeVersions()
    {
        var appId = Guid.NewGuid();
        _tenant.Id.Returns(Guid.NewGuid());
        _versions = new TokenVersions(appId, 4, 9, 2);

        var claims = ReadClaims().ToList();

        claims.Single(c => c.Type == TokenClaimTypes.AppId).Value.ShouldBe(appId.ToString());
        claims.Single(c => c.Type == TokenClaimTypes.TenantConfigVersion).Value.ShouldBe("4");
        claims.Single(c => c.Type == TokenClaimTypes.AppScopeVersion).Value.ShouldBe("9");
    }

    [Fact]
    public void Issue_ForTheHost_OmitsTenantAndScopeVersions()
    {
        _tenant.Id.Returns((Guid?)null);

        var claims = ReadClaims().ToList();

        claims.ShouldNotContain(c => c.Type == TokenClaimTypes.TenantConfigVersion);
        claims.ShouldNotContain(c => c.Type == TokenClaimTypes.AppScopeVersion);
    }

    private IEnumerable<System.Security.Claims.Claim> ReadClaims()
    {
        var token = _issuer.Issue(
            Account.Create(
                Guid.CreateVersion7(),
                "root",
                Email.Create("root@novacore.local"),
                "hash"),
            ["a-service:b:c"],
            _versions);

        return new JwtSecurityTokenHandler().ReadJwtToken(token.Value).Claims;
    }
}
