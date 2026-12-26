using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

using Microsoft.IdentityModel.Tokens;

using NovaCore.Accounts.Application.Abstractions.Security;
using NovaCore.Accounts.Domain.Auth.Accounts;
using NovaCore.BuildingBlock.MultiTenancy.Context;
using NovaCore.BuildingBlock.SharedKernel.Constants;

namespace NovaCore.Accounts.Infrastructure.Security.Jwt;

/// <summary>
/// Issues signed access tokens that other services validate with the shared settings
/// </summary>
public sealed class JwtAccessTokenIssuer(
    IOptions<JwtSettings> options,
    ICurrentTenant currentTenant) : IAccessTokenIssuer
{
    private readonly JwtSettings _settings = options.Value;

    public AccessToken Issue(
        Account account,
        IReadOnlyCollection<string> permissions,
        TokenVersions versions)
    {
        var jwtId = Guid.CreateVersion7();
        var expiresAt = DateTime.UtcNow.AddMinutes(
            _settings.AccessTokenExpirationMinutes);
        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_settings.SecretKey)),
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            _settings.Issuer,
            _settings.Audience,
            BuildClaims(
                account,
                currentTenant.Id,
                jwtId,
                permissions,
                versions),
            expires: expiresAt,
            signingCredentials: credentials);

        return new AccessToken(
            new JwtSecurityTokenHandler().WriteToken(token),
            jwtId,
            expiresAt);
    }

    /// <summary>
    /// Describes the account and its permissions as claims
    /// </summary>
    /// <param name="account">Account</param>
    /// <param name="tenantId">Current tenant, null for the host</param>
    /// <param name="jwtId">Id of the token</param>
    /// <param name="permissions">Permission keys</param>
    /// <param name="versions">Versions the token carries</param>
    /// <returns>A collection of claims</returns>
    private static List<Claim> BuildClaims(
        Account account,
        Guid? tenantId,
        Guid jwtId,
        IReadOnlyCollection<string> permissions,
        TokenVersions versions)
    {
        List<Claim> claims =
        [
            new(JwtRegisteredClaimNames.Jti, jwtId.ToString()),
            new(ClaimTypes.NameIdentifier, account.Id.ToString()),
            new(ClaimTypes.Name, account.Username),
            new(ClaimTypes.Email, account.Email.Value),
            .. permissions.Select(x => new Claim(AppClaimTypes.Permission, x)),
        ];

        if (permissions.Contains(Permissions.Root))
            claims.Add(new(AppClaimTypes.IsRoot, bool.TrueString));

        claims.Add(new(TokenClaimTypes.AuthVersion, versions.Auth.ToString()));

        if (tenantId is not null)
        {
            claims.Add(new(AppClaimTypes.TenantId, tenantId.Value.ToString()));
            claims.Add(new(TokenClaimTypes.TenantConfigVersion, versions.TenantConfig.ToString()));
        }

        if (versions.AppId is not null)
            claims.Add(new(TokenClaimTypes.AppId, versions.AppId.Value.ToString()));

        if (tenantId is not null && versions.AppId is not null)
            claims.Add(new(TokenClaimTypes.AppScopeVersion, versions.AppScope.ToString()));

        return claims;
    }
}
