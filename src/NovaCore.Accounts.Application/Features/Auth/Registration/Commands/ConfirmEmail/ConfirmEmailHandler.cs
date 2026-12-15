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
    IAuthAttemptGuard attemptGuard,
    TimeProvider timeProvider) : ICommandHandler<ConfirmEmailCommand>
{
    private const string _invalidCode = "The code is invalid or expired.";

    public async Task Handle(
        ConfirmEmailCommand request,
        CancellationToken ct = default)
    {
        var username = Account.NormalizeUsername(request.Identifier);
        await attemptGuard.EnsureCodeAllowedAsync(
            AuthCodePurpose.EmailConfirmation,
            username,
            ct);

        var account = await accountReadService.FindByLoginAsync(username, ct);
        if (account is null)
        {
            await attemptGuard.RegisterCodeFailureAsync(
                AuthCodePurpose.EmailConfirmation,
                username,
                ct);

            throw new ValidationException(nameof(request.Code), _invalidCode);
        }

        var codeHash = emailVerificationService.HashCode(request.Code.Trim());
        var now = timeProvider.GetUtcNow().UtcDateTime;

        var confirmed = await accountWriteService.ConfirmEmailAsync(
            account.Id,
            codeHash,
            now,
            ct);
        if (!confirmed)
        {
            await attemptGuard.RegisterCodeFailureAsync(
                AuthCodePurpose.EmailConfirmation,
                username,
                ct);

            throw new ValidationException(nameof(request.Code), _invalidCode);
        }

        await attemptGuard.ResetCodeAsync(
            AuthCodePurpose.EmailConfirmation,
            username,
            ct);
    }
}
