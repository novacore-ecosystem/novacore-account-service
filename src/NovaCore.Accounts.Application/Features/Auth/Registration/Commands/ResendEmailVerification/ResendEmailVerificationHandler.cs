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
    IOptions<AuthSettings> options,
    TimeProvider timeProvider) : ICommandHandler<ResendEmailVerificationCommand>
{
    private readonly AuthSettings _settings = options.Value;

    public async Task Handle(
        ResendEmailVerificationCommand request,
        CancellationToken ct = default)
    {
        var account = await accountReadService.FindByLoginAsync(Account.NormalizeUsername(request.Identifier), ct);
        var now = timeProvider.GetUtcNow().UtcDateTime;

        // Same outcome for unknown and verified accounts so callers cannot probe them
        if (account is null || !account.CanSendEmailVerification(_settings.EmailVerificationResendInterval, now)) return;

        var code = emailVerificationService.NewCode();
        var codeHash = emailVerificationService.HashCode(code);
        var expiresAt = now.Add(_settings.EmailVerificationLifetime);

        await accountWriteService.IssueEmailVerificationAsync(
            account.Id,
            codeHash,
            expiresAt,
            now,
            ct);
        await emailVerificationService.SendAsync(
            account.Email.Value,
            code,
            ct);
    }
}
