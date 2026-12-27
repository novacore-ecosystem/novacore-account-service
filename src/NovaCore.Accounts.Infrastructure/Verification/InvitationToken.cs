using System.Buffers.Text;
using System.Security.Cryptography;

namespace NovaCore.Accounts.Infrastructure.Verification;

internal static class InvitationToken
{
    private const int _size = 32;

    /// <summary>
    /// Creates a random token that is safe in a link
    /// </summary>
    /// <returns>The token</returns>
    internal static string New()
        => Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(_size));
}
