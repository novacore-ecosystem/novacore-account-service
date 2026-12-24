using System.IdentityModel.Tokens.Jwt;

using Microsoft.Extensions.Options;

using NovaCore.Accounts.Infrastructure.Security.Jwt;
using NovaCore.BuildingBlock.MultiTenancy.Context;
using NovaCore.BuildingBlock.SharedKernel.Constants;

namespace NovaCore.Accounts.UnitTests.Infrastructure.Security;

public sealed class JwtAccessTokenIssuerTests
{
    private readonly ICurrentTenant _tenant = Substitute.For<ICurrentTenant>();
    private readonly JwtAccessTokenIssuer _issuer;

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

    private IEnumerable<System.Security.Claims.Claim> ReadClaims()
    {
        var token = _issuer.Issue(
            Account.Create(
                Guid.CreateVersion7(),
                "root",
                Email.Create("root@novacore.local"),
                "hash"),
            ["a-service:b:c"]);

        return new JwtSecurityTokenHandler().ReadJwtToken(token.Value).Claims;
    }
}
