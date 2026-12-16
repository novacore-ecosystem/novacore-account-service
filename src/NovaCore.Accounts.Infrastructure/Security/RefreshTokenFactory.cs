using System.Security.Cryptography;
using System.Text;

using NovaCore.Accounts.Application.Abstractions.Security;

namespace NovaCore.Accounts.Infrastructure.Security;

public sealed class RefreshTokenFactory : IRefreshTokenFactory
{
    private const int _byteLength = 64;

    public RefreshTokenValue Create()
    {
        var value = Convert.ToBase64String(
            RandomNumberGenerator.GetBytes(_byteLength));

        return new RefreshTokenValue(value, Hash(value));
    }

    public string Hash(string value)
        => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
}
