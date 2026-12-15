using NovaCore.Accounts.Application.Abstractions.Caching;
using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.Accounts.Application.Abstractions.Security;
using NovaCore.Accounts.Application.Abstractions.Verification;

using ValidationException = NovaCore.BuildingBlock.Application.Exceptions.ValidationException;

namespace NovaCore.Accounts.Application.Features.Users.Commands.ConfirmEmailChange;

public sealed class ConfirmEmailChangeHandler(
    ICurrentUserService currentUser,
    IAccountWriteService accountWriteService,
    IEmailVerificationService emailVerificationService,
    IAccountSnapshotCache snapshotCache,
    IAuthAttemptGuard attemptGuard,
    TimeProvider timeProvider) : ICommandHandler<ConfirmEmailChangeCommand>
{
    public async Task Handle(
        ConfirmEmailChangeCommand request,
        CancellationToken ct = default)
    {
        var id = currentUser.GetUserId()
            ?? throw new UnauthorizedException();

        var subject = id.ToString();
        await attemptGuard.EnsureCodeAllowedAsync(
            AuthCodePurpose.EmailChange,
            subject,
            ct);

        var codeHash = emailVerificationService.HashCode(request.Code.Trim());
        var now = timeProvider.GetUtcNow().UtcDateTime;

        var changed = await accountWriteService.ConfirmEmailChangeAsync(
            id,
            codeHash,
            now,
            ct);
        if (!changed)
        {
            await attemptGuard.RegisterCodeFailureAsync(
                AuthCodePurpose.EmailChange,
                subject,
                ct);

            throw new ValidationException(nameof(request.Code), "The code is invalid or expired.");
        }

        await attemptGuard.ResetCodeAsync(
            AuthCodePurpose.EmailChange,
            subject,
            ct);
        await snapshotCache.InvalidateAsync(id, ct);
    }
}
