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
    IOptions<AuthSettings> options,
    TimeProvider timeProvider) : ICommandHandler<ResendAppLinkCodeCommand>
{
    private readonly AuthSettings _settings = options.Value;

    public async Task Handle(
        ResendAppLinkCodeCommand request,
        CancellationToken ct = default)
    {
        var settings = await clientSettingsReader.GetAsync(request.ClientKey, ct);

        var account = await accountReadService.FindByLoginAsync(Account.NormalizeUsername(request.Identifier), ct);
        var link = settings.AppId is null || account is null
            ? null
            : await accountAppReadService.FindAsync(
                account.Id,
                settings.AppId.Value,
                ct);

        // Same outcome whatever the reason so callers cannot probe accounts
        if (account is null || link is null || !link.CanResend(_settings.EmailVerificationResendInterval)) return;

        var code = emailVerificationService.NewCode();
        var codeHash = emailVerificationService.HashCode(code);
        var expiresAt = timeProvider.GetUtcNow().UtcDateTime.Add(_settings.EmailVerificationLifetime);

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
