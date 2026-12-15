using Microsoft.Extensions.Options;

using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.Accounts.Application.Abstractions.Security;
using NovaCore.Accounts.Application.Abstractions.Verification;
using NovaCore.Accounts.Domain.Auth.Accounts;

namespace NovaCore.Accounts.Application.Features.Auth.Passwords.Commands.ForgotPassword;

public sealed class ForgotPasswordHandler(
    IAccountReadService accountReadService,
    IPasswordResetCodes passwordResetCodes,
    IEmailVerificationService emailVerificationService,
    IAuthAttemptGuard attemptGuard,
    IOptions<AuthSettings> options) : ICommandHandler<ForgotPasswordCommand>
{
    private readonly AuthSettings _settings = options.Value;

    public async Task Handle(
        ForgotPasswordCommand request,
        CancellationToken ct = default)
    {
        var username = Account.NormalizeUsername(request.Identifier);

        // Waits for known and unknown names alike so callers cannot probe accounts
        await attemptGuard.StartResendAsync(
            AuthCodePurpose.PasswordReset,
            username,
            ct);

        var account = await accountReadService.FindByLoginAsync(username, ct);
        var canReset = account is not null && account.EmailConfirmed && account.CanSignIn();
        if (!canReset) return;

        var code = emailVerificationService.NewCode();
        var codeHash = emailVerificationService.HashCode(code);

        await passwordResetCodes.StoreAsync(
            account!.Id,
            codeHash,
            _settings.EmailVerificationLifetime,
            ct);
        await emailVerificationService.SendAsync(
            account.Email.Value,
            code,
            ct);
    }
}
