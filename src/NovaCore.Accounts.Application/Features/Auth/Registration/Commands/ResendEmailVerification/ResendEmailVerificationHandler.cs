using Microsoft.Extensions.Options;

using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.Accounts.Application.Abstractions.Security;
using NovaCore.Accounts.Application.Abstractions.Verification;
using NovaCore.Accounts.Domain.Auth.Accounts;

namespace NovaCore.Accounts.Application.Features.Auth.Registration.Commands.ResendEmailVerification;

public sealed class ResendEmailVerificationHandler(
    IAccountReadService accountReadService,
    IAccountWriteService accountWriteService,
    IEmailVerificationService emailVerificationService,
    IAuthAttemptGuard attemptGuard,
    IOptions<AuthSettings> options,
    TimeProvider timeProvider) : ICommandHandler<ResendEmailVerificationCommand>
{
    private readonly AuthSettings _settings = options.Value;

    public async Task Handle(
        ResendEmailVerificationCommand request,
        CancellationToken ct = default)
    {
        var username = Account.NormalizeUsername(request.Identifier);

        // Waits for known and unknown names alike so callers cannot probe accounts
        await attemptGuard.StartResendAsync(
            AuthCodePurpose.EmailConfirmation,
            username,
            ct);

        var account = await accountReadService.FindByLoginAsync(username, ct);
        if (account is null || account.EmailConfirmed) return;

        var now = timeProvider.GetUtcNow().UtcDateTime;
        var code = emailVerificationService.NewCode();
        var codeHash = emailVerificationService.HashCode(code);
        var expiresAt = now.Add(_settings.EmailVerificationLifetime);

        await accountWriteService.IssueEmailVerificationAsync(
            account.Id,
            codeHash,
            expiresAt,
            ct);
        await emailVerificationService.SendAsync(
            account.Email.Value,
            code,
            ct);
    }
}
