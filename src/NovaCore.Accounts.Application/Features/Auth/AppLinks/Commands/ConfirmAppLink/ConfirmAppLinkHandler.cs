using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.Accounts.Application.Abstractions.Security;
using NovaCore.Accounts.Application.Abstractions.Settings;
using NovaCore.Accounts.Application.Abstractions.Verification;
using NovaCore.Accounts.Domain.Auth.Accounts;
using NovaCore.Accounts.Domain.Auth.Enums;

using ValidationException = NovaCore.BuildingBlock.Application.Exceptions.ValidationException;

namespace NovaCore.Accounts.Application.Features.Auth.AppLinks.Commands.ConfirmAppLink;

public sealed class ConfirmAppLinkHandler(
    IAccountReadService accountReadService,
    IAccountAppReadService accountAppReadService,
    IAccountAppWriteService accountAppWriteService,
    IClientSettingsReader clientSettingsReader,
    IEmailVerificationService emailVerificationService,
    IAuthAttemptGuard attemptGuard) : ICommandHandler<ConfirmAppLinkCommand>
{
    private const string _invalidCode = "The code is invalid or expired.";

    public async Task Handle(
        ConfirmAppLinkCommand request,
        CancellationToken ct = default)
    {
        var settings = await clientSettingsReader.GetAsync(
            request.ClientKey,
            ct);

        var username = Account.NormalizeUsername(request.Identifier);
        await attemptGuard.EnsureCodeAllowedAsync(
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
        var isLinkPending = link is not null && link.Status == AccountAppStatus.PendingVerification;
        if (!isLinkPending)
        {
            await attemptGuard.RegisterCodeFailureAsync(
                AuthCodePurpose.AppLink,
                username,
                ct);

            throw new ValidationException(nameof(request.Code), _invalidCode);
        }

        var codeHash = emailVerificationService.HashCode(request.Code.Trim());

        var confirmed = await accountAppWriteService.ConfirmAsync(
            link!.Id,
            codeHash,
            ct);
        if (!confirmed)
        {
            await attemptGuard.RegisterCodeFailureAsync(
                AuthCodePurpose.AppLink,
                username,
                ct);

            throw new ValidationException(nameof(request.Code), _invalidCode);
        }

        await attemptGuard.ResetCodeAsync(
            AuthCodePurpose.AppLink,
            username,
            ct);
    }
}
