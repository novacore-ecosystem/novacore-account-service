using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.Accounts.Application.Abstractions.Security;
using NovaCore.Accounts.Application.Abstractions.Verification;
using NovaCore.Accounts.Domain.Auth.Accounts;
using NovaCore.Accounts.Domain.Auth.Enums;
using NovaCore.BuildingBlock.Application.Abstractions.Security;

using ValidationException = NovaCore.BuildingBlock.Application.Exceptions.ValidationException;

namespace NovaCore.Accounts.Application.Features.Auth.Passwords.Commands.ResetPassword;

public sealed class ResetPasswordHandler(
    IAccountReadService accountReadService,
    IAccountWriteService accountWriteService,
    ISessionWriteService sessionWriteService,
    IPasswordResetCodes passwordResetCodes,
    IEmailVerificationService emailVerificationService,
    IPasswordService passwordService,
    IAuthAttemptGuard attemptGuard,
    IUnitOfWork unitOfWork) : ICommandHandler<ResetPasswordCommand>
{
    private const string _invalidCode = "The code is invalid or expired.";

    public async Task Handle(
        ResetPasswordCommand request,
        CancellationToken ct = default)
    {
        var username = Account.NormalizeUsername(request.Identifier);
        await attemptGuard.EnsureCodeAllowedAsync(
            AuthCodePurpose.PasswordReset,
            username,
            ct);

        var account = await accountReadService.FindByLoginAsync(username, ct);
        var codeHash = emailVerificationService.HashCode(request.Code.Trim());
        var isCodeRight = account is not null
            && await passwordResetCodes.TryConsumeAsync(
                account.Id,
                codeHash,
                ct);
        if (!isCodeRight)
        {
            await attemptGuard.RegisterCodeFailureAsync(
                AuthCodePurpose.PasswordReset,
                username,
                ct);

            throw new ValidationException(nameof(request.Code), _invalidCode);
        }

        var accountId = account!.Id;
        var passwordHash = passwordService.Hash(request.NewPassword);

        await unitOfWork.ExecuteTransactionAsync(
            async () =>
            {
                await accountWriteService.ChangePasswordAsync(
                    accountId,
                    passwordHash,
                    ct);
                await sessionWriteService.RevokeAllAsync(
                    accountId,
                    RevocationReason.PasswordChanged,
                    ct);
            },
            ct: ct);

        await attemptGuard.ResetCodeAsync(
            AuthCodePurpose.PasswordReset,
            username,
            ct);
        await attemptGuard.ResetLoginAsync(username, ct);
    }
}
