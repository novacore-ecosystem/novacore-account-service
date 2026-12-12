using Microsoft.Extensions.Options;

using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.Accounts.Application.Abstractions.Security;
using NovaCore.Accounts.Application.Abstractions.Verification;
using NovaCore.Accounts.Domain.Auth.Accounts;
using NovaCore.BuildingBlock.Application.Abstractions.Security;
using NovaCore.BuildingBlock.Domain.ValueObjects;

namespace NovaCore.Accounts.Application.Features.Users.Commands.RequestEmailChange;

public sealed class RequestEmailChangeHandler(
    ICurrentUserService currentUser,
    IAccountReadService accountReadService,
    IAccountWriteService accountWriteService,
    IPasswordService passwordService,
    IEmailVerificationService emailVerificationService,
    IOptions<AuthSettings> options,
    TimeProvider timeProvider) : ICommandHandler<RequestEmailChangeCommand>
{
    private readonly AuthSettings _settings = options.Value;

    public async Task Handle(
        RequestEmailChangeCommand request,
        CancellationToken ct = default)
    {
        var id = currentUser.GetUserId()
            ?? throw new UnauthorizedException();
        var account = await accountReadService.FindByIdAsync(id, ct)
            ?? throw new NotFoundException(nameof(Account), id);
        if (!passwordService.Verify(account.PasswordHash, request.Password))
            throw new UnauthorizedException("Invalid password.");

        var newEmail = Email.Create(request.NewEmail.Trim());
        if (await accountReadService.FindIdByEmailAsync(newEmail.Value, ct) is not null)
            throw new ConflictException("Email is already registered.");

        var now = timeProvider.GetUtcNow().UtcDateTime;
        var code = emailVerificationService.NewCode();
        var codeHash = emailVerificationService.HashCode(code);
        var expiresAt = now.Add(_settings.EmailVerificationLifetime);

        await accountWriteService.RequestEmailChangeAsync(
            id,
            newEmail,
            codeHash,
            expiresAt,
            now,
            ct);
        await emailVerificationService.SendAsync(
            newEmail.Value,
            code,
            ct);
    }
}
