using Microsoft.Extensions.Logging;

using NovaCore.Accounts.Application.Abstractions.Verification;

namespace NovaCore.Accounts.Infrastructure.Verification;

/// <summary>
/// Stand-in for email delivery: the code is fixed and written to the log
/// </summary>
/// <remarks>
/// Used while notifications are switched off.
/// </remarks>
public sealed class LoggingEmailVerificationService(
    ILogger<LoggingEmailVerificationService> logger) : IEmailVerificationService
{
    private const string _fixedCode = "123456";

    public string NewCode() => _fixedCode;

    public string HashCode(string code) => VerificationCodeHash.Of(code);

    public Task SendAsync(
        string email,
        string code,
        CancellationToken ct = default)
    {
        logger.LogInformation(
            "Email verification code for {Email}: {Code}",
            email,
            code);

        return Task.CompletedTask;
    }
}
