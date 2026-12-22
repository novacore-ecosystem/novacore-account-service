using Microsoft.Extensions.Options;

using NovaCore.Accounts.Application.Abstractions.Security;
using NovaCore.Accounts.Application.Abstractions.Settings;
using NovaCore.Accounts.Application.Abstractions.Verification;
using NovaCore.Accounts.Domain.Auth.Accounts;
using NovaCore.Accounts.Domain.Auth.Enums;
using NovaCore.BuildingBlock.Application.Abstractions.Security;
using NovaCore.BuildingBlock.Domain.Messages;

using ValidationException = NovaCore.BuildingBlock.Application.Exceptions.ValidationException;

namespace NovaCore.Accounts.Application.Features.Auth.AppLinks.Commands.LinkApp;

public sealed class LinkAppHandler(
    IAccountReadService accountReadService,
    IAccountAppReadService accountAppReadService,
    IAccountAppWriteService accountAppWriteService,
    ISessionWriteService sessionWriteService,
    IClientSettingsReader clientSettingsReader,
    IPasswordService passwordService,
    IAuthAttemptGuard attemptGuard,
    IEmailVerificationService emailVerificationService,
    IOptions<AuthSettings> options,
    TimeProvider timeProvider,
    IUnitOfWork unitOfWork) : ICommandHandler<LinkAppCommand>
{
    private readonly AuthSettings _settings = options.Value;

    public async Task Handle(
        LinkAppCommand request,
        CancellationToken ct = default)
    {
        var settings = await clientSettingsReader.GetAsync(
            request.ClientKey,
            ct);
        if (settings.AppId is null)
            throw new ValidationException(nameof(request.ClientKey), "A client key is required to link an app.");

        var username = Account.NormalizeUsername(request.Identifier);
        await attemptGuard.EnsureLoginAllowedAsync(username, ct);

        var account = await accountReadService.FindByLoginAsync(username, ct);
        if (account is null)
        {
            await attemptGuard.RegisterLoginFailureAsync(username, ct);

            throw new UnauthorizedException(
                MessageCodes.InvalidCredentials,
                "Invalid username or password.");
        }

        var isPasswordValid = passwordService.Verify(
            account.PasswordHash,
            request.Password);
        if (!isPasswordValid)
        {
            await attemptGuard.RegisterLoginFailureAsync(username, ct);
            await sessionWriteService.RecordFailedLoginAsync(
                account.Id,
                request.IpAddress,
                request.UserAgent,
                LoginResult.InvalidCredentials,
                settings.AppId,
                settings.ClientId,
                ct);

            throw new UnauthorizedException(
                MessageCodes.InvalidCredentials,
                "Invalid username or password.");
        }

        await attemptGuard.ResetLoginAsync(username, ct);

        var existing = await accountAppReadService.FindAsync(
            account.Id,
            settings.AppId.Value,
            ct);
        if (existing is not null)
            throw new ConflictException("The account is already linked to this app.");

        var now = timeProvider.GetUtcNow().UtcDateTime;
        var code = emailVerificationService.NewCode();
        var link = AccountApp.CreatePending(
            account.Id,
            settings.AppId.Value,
            settings.ClientId,
            passwordService.Hash(request.AppPassword),
            emailVerificationService.HashCode(code),
            now.Add(_settings.EmailVerificationLifetime));

        await unitOfWork.ExecuteTransactionAsync(
            async () =>
            {
                await accountAppWriteService.AddAsync(link, ct);
                await unitOfWork.SaveChangesAsync(ct);
            },
            ct: ct);
        await emailVerificationService.SendAsync(
            account.Email.Value,
            code,
            ct);
    }
}
