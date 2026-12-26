using NovaCore.Accounts.Application.Abstractions.Security;
using NovaCore.Accounts.Application.Abstractions.Verification;
using NovaCore.Accounts.Domain.Auth.Accounts;
using NovaCore.BuildingBlock.Application.Abstractions.Security;

using ValidationException = NovaCore.BuildingBlock.Application.Exceptions.ValidationException;

namespace NovaCore.Accounts.Application.Features.Auth.Invitations.Commands.AcceptInvitation;

public sealed class AcceptInvitationHandler(
    IAccountReadService accountReadService,
    IAccountWriteService accountWriteService,
    IEmailVerificationService emailVerificationService,
    IPasswordService passwordService,
    IAuthAttemptGuard attemptGuard,
    TimeProvider timeProvider) : ICommandHandler<AcceptInvitationCommand>
{
    private const string _invalidCode = "The code is invalid or expired.";

    public async Task Handle(
        AcceptInvitationCommand request,
        CancellationToken ct = default)
    {
        var username = Account.NormalizeUsername(request.Identifier);
        await attemptGuard.EnsureCodeAllowedAsync(
            AuthCodePurpose.Invitation,
            username,
            ct);

        var account = await accountReadService.FindByLoginAsync(username, ct);
        var codeHash = emailVerificationService.HashCode(request.Code.Trim());
        var now = timeProvider.GetUtcNow().UtcDateTime;

        var isAccepted = account is not null
            && await accountWriteService.AcceptInvitationAsync(
                account.Id,
                codeHash,
                passwordService.Hash(request.Password),
                now,
                ct);
        if (!isAccepted)
        {
            await attemptGuard.RegisterCodeFailureAsync(
                AuthCodePurpose.Invitation,
                username,
                ct);

            throw new ValidationException(nameof(request.Code), _invalidCode);
        }

        await attemptGuard.ResetCodeAsync(
            AuthCodePurpose.Invitation,
            username,
            ct);
    }
}
