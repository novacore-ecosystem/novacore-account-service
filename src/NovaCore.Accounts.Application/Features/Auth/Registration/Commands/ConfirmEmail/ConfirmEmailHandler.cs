using Microsoft.Extensions.Options;

using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.Accounts.Application.Abstractions.Security;
using NovaCore.Accounts.Application.Abstractions.Verification;
using NovaCore.Accounts.Domain.Auth.Accounts;

using ValidationException = NovaCore.BuildingBlock.Application.Exceptions.ValidationException;

namespace NovaCore.Accounts.Application.Features.Auth.Registration.Commands.ConfirmEmail;

public sealed class ConfirmEmailHandler(
    IAccountReadService accountReadService,
    IAccountWriteService accountWriteService,
    IEmailVerificationService emailVerificationService,
    IOptions<AuthSettings> options,
    TimeProvider timeProvider) : ICommandHandler<ConfirmEmailCommand>
{
    private const string _invalidCode = "The code is invalid or expired.";

    private readonly AuthSettings _settings = options.Value;

    public async Task Handle(
        ConfirmEmailCommand request,
        CancellationToken ct = default)
    {
        var account = await accountReadService.FindByLoginAsync(Account.NormalizeUsername(request.Identifier), ct)
            ?? throw new ValidationException(nameof(request.Code), _invalidCode);

        var codeHash = emailVerificationService.HashCode(request.Code.Trim());
        var now = timeProvider.GetUtcNow().UtcDateTime;
        var confirmed = false;

        await accountWriteService.UpdateAsync(
            account.Id,
            x => confirmed = x.TryConfirmEmail(codeHash, _settings.MaxEmailVerificationFailures, now),
            ct);

        if (!confirmed)
            throw new ValidationException(nameof(request.Code), _invalidCode);
    }
}
