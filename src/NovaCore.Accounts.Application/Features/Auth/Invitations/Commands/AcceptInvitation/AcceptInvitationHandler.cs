using NovaCore.Accounts.Application.Abstractions.Security;
using NovaCore.Accounts.Application.Abstractions.Verification;
using NovaCore.Accounts.Domain.Auth.Accounts;
using NovaCore.Accounts.Domain.Auth.Enums;
using NovaCore.BuildingBlock.Application.Abstractions.Security;

using ValidationException = NovaCore.BuildingBlock.Application.Exceptions.ValidationException;

namespace NovaCore.Accounts.Application.Features.Auth.Invitations.Commands.AcceptInvitation;

public sealed class AcceptInvitationHandler(
    IAccountReadService accountReadService,
    IAccountWriteService accountWriteService,
    IEmailVerificationService emailVerificationService,
    IPasswordService passwordService,
    IAuthAttemptGuard attemptGuard,
    AppInvitations appInvitations,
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
        var passwordHash = string.IsNullOrEmpty(request.Password)
            ? null
            : passwordService.Hash(request.Password);

        var isAccepted = account?.Status switch
        {
            AccountStatus.Invited => await AcceptNewAsync(
                account.Id,
                codeHash,
                passwordHash,
                ct),
            AccountStatus.Active => await appInvitations.AcceptAsync(
                account.Id,
                codeHash,
                passwordHash,
                ct) > 0,
            _ => false,
        };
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

    /// <summary>
    /// Sets the first password of a new account and opens its invited apps
    /// </summary>
    /// <param name="accountId">Account id</param>
    /// <param name="codeHash">Hash of the token entered</param>
    /// <param name="passwordHash">Hash of the chosen password</param>
    /// <returns>True when the invitation was accepted</returns>
    private async Task<bool> AcceptNewAsync(
        Guid accountId,
        string codeHash,
        string? passwordHash,
        CancellationToken ct)
    {
        if (passwordHash is null)
            throw new ValidationException(nameof(AcceptInvitationCommand.Password), "A password is required.");

        var isAccepted = await accountWriteService.AcceptInvitationAsync(
            accountId,
            codeHash,
            passwordHash,
            timeProvider.GetUtcNow().UtcDateTime,
            ct);
        if (!isAccepted) return false;

        // The account password serves these apps too
        await appInvitations.AcceptAsync(
            accountId,
            codeHash,
            passwordHash: null,
            ct);

        return true;
    }
}
