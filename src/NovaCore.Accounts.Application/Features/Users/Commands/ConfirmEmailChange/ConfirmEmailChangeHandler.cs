using Microsoft.Extensions.Options;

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
    IOptions<AuthSettings> options,
    TimeProvider timeProvider) : ICommandHandler<ConfirmEmailChangeCommand>
{
    private readonly AuthSettings _settings = options.Value;

    public async Task Handle(
        ConfirmEmailChangeCommand request,
        CancellationToken ct = default)
    {
        var id = currentUser.GetUserId()
            ?? throw new UnauthorizedException();

        var codeHash = emailVerificationService.HashCode(request.Code.Trim());
        var now = timeProvider.GetUtcNow().UtcDateTime;

        var changed = await accountWriteService.ConfirmEmailChangeAsync(
            id,
            codeHash,
            _settings.MaxEmailVerificationFailures,
            now,
            ct);

        if (!changed)
            throw new ValidationException(nameof(request.Code), "The code is invalid or expired.");

        await snapshotCache.InvalidateAsync(id, ct);
    }
}
