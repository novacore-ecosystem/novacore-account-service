using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.Accounts.Application.Abstractions.Security;
using NovaCore.Accounts.Domain.Auth.Accounts;
using NovaCore.Accounts.Domain.Auth.Enums;
using NovaCore.BuildingBlock.Application.Abstractions.Security;

namespace NovaCore.Accounts.Application.Features.Auth.Passwords.Commands.ChangePassword;

public sealed class ChangePasswordHandler(
    ICurrentUserService currentUser,
    IAccountReadService accountReadService,
    IAccountWriteService accountWriteService,
    ISessionWriteService sessionWriteService,
    IPasswordService passwordService,
    IAuthAttemptGuard attemptGuard,
    IUnitOfWork unitOfWork) : ICommandHandler<ChangePasswordCommand>
{
    public async Task Handle(
        ChangePasswordCommand request,
        CancellationToken ct = default)
    {
        var id = currentUser.GetUserId()
            ?? throw new UnauthorizedException();

        var subject = id.ToString();
        await attemptGuard.EnsureLoginAllowedAsync(subject, ct);

        var account = await accountReadService.FindByIdAsync(id, ct)
            ?? throw new NotFoundException(nameof(Account), id);

        var isPasswordValid = passwordService.Verify(
            account.PasswordHash,
            request.CurrentPassword);
        if (!isPasswordValid)
        {
            await attemptGuard.RegisterLoginFailureAsync(subject, ct);

            throw new UnauthorizedException("Invalid password.");
        }

        await attemptGuard.ResetLoginAsync(subject, ct);

        var passwordHash = passwordService.Hash(request.NewPassword);

        await unitOfWork.ExecuteTransactionAsync(
            async () =>
            {
                await accountWriteService.ChangePasswordAsync(
                    id,
                    passwordHash,
                    ct);
                await sessionWriteService.RevokeAllAsync(
                    id,
                    RevocationReason.PasswordChanged,
                    ct);
            },
            ct: ct);
    }
}
