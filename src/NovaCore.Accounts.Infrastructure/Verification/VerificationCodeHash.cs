using System.Security.Cryptography;
using System.Text;

namespace NovaCore.Accounts.Infrastructure.Verification;

internal static class VerificationCodeHash
{
    /// <summary>
    /// Hashes a code for storage and comparison.
    /// </summary>
    /// <param name="code">Code</param>
    /// <returns>The hash</returns>
    internal static string Of(string code)
        => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(code)));
}
