using Microsoft.Extensions.Options;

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
    IOptions<AuthSettings> options) : ICommandHandler<ConfirmAppLinkCommand>
{
    private const string _invalidCode = "The code is invalid or expired.";

    private readonly AuthSettings _settings = options.Value;

    public async Task Handle(
        ConfirmAppLinkCommand request,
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
        if (link is null || link.Status != AccountAppStatus.PendingVerification)
            throw new ValidationException(nameof(request.Code), _invalidCode);

        var codeHash = emailVerificationService.HashCode(request.Code.Trim());

        var confirmed = await accountAppWriteService.ConfirmAsync(
            link.Id,
            codeHash,
            _settings.MaxEmailVerificationFailures,
            ct);
        if (!confirmed)
            throw new ValidationException(nameof(request.Code), _invalidCode);
    }
}
