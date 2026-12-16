using Microsoft.Extensions.Options;

using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.Accounts.Application.Abstractions.Security;
using NovaCore.Accounts.Application.Abstractions.Settings;
using NovaCore.Accounts.Application.Abstractions.Verification;
using NovaCore.Accounts.Domain.Auth.Accounts;

namespace NovaCore.Accounts.Application.Features.Auth.AppLinks.Commands.ResendAppLinkCode;

public sealed class ResendAppLinkCodeHandler(
    IAccountReadService accountReadService,
    IAccountAppReadService accountAppReadService,
    IAccountAppWriteService accountAppWriteService,
    IClientSettingsReader clientSettingsReader,
    IEmailVerificationService emailVerificationService,
    IAuthAttemptGuard attemptGuard,
    IOptions<AuthSettings> options,
    TimeProvider timeProvider) : ICommandHandler<ResendAppLinkCodeCommand>
{
    private readonly AuthSettings _settings = options.Value;

    public async Task Handle(
        ResendAppLinkCodeCommand request,
        CancellationToken ct = default)
    {
        var settings = await clientSettingsReader.GetAsync(
            request.ClientKey,
            ct);

        var username = Account.NormalizeUsername(request.Identifier);

        // Waits for known and unknown names alike so callers cannot probe accounts
        await attemptGuard.StartResendAsync(
            AuthCodePurpose.AppLink,
            username,
            ct);

        var account = await accountReadService.FindByLoginAsync(username, ct);
        var link = settings.AppId is null || account is null
            ? null
            : await accountAppReadService.FindAsync(
                account.Id,
                settings.AppId.Value,
                ct);
        if (account is null || link is null) return;
        if (!link.CanResend()) return;

        var code = emailVerificationService.NewCode();
        var codeHash = emailVerificationService.HashCode(code);
        var expiresAt = timeProvider
            .GetUtcNow()
            .UtcDateTime
            .Add(_settings.EmailVerificationLifetime);

        await accountAppWriteService.ResendCodeAsync(
            link.Id,
            codeHash,
            expiresAt,
            ct);
        await emailVerificationService.SendAsync(
            account.Email.Value,
            code,
            ct);
    }
}
