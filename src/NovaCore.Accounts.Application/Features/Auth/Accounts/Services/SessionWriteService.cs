using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.Accounts.Domain.Auth.Accounts;
using NovaCore.Accounts.Domain.Auth.Enums;
using NovaCore.Accounts.Domain.Auth.ValueObjects;
using NovaCore.BuildingBlock.Application.Abstractions.Services;

namespace NovaCore.Accounts.Application.Features.Auth.Accounts.Services;

public sealed class SessionWriteService(
    IAccountRepository accountRepository,
    ISessionRepository sessionRepository,
    IRefreshTokenRepository refreshTokenRepository,
    ILoginHistoryRepository loginHistoryRepository,
    IUnitOfWork unitOfWork) : ISessionWriteService, IAppService
{
    public async Task RecordFailedLoginAsync(
        Guid accountId,
        string ipAddress,
        string? userAgent,
        LoginResult result,
        Guid? appId = null,
        Guid? clientId = null,
        CancellationToken ct = default)
    {
        var history = LoginHistory.Record(
            accountId,
            IpAddress.Create(ipAddress),
            result,
            userAgent: userAgent,
            appId: appId,
            clientId: clientId);

        await loginHistoryRepository.AddAsync(history, ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task OpenAsync(
        Guid accountId,
        string ipAddress,
        string? userAgent,
        Guid jwtId,
        string refreshTokenHash,
        DateTime refreshExpiresAt,
        Guid? appId = null,
        Guid? clientId = null,
        CancellationToken ct = default)
    {
        // Session and its token
        var ip = IpAddress.Create(ipAddress);
        var session = Session.Start(
            accountId,
            ip,
            refreshExpiresAt,
            userAgent: userAgent,
            appId: appId,
            clientId: clientId);
        var token = RefreshToken.Issue(
            accountId,
            jwtId,
            refreshTokenHash,
            refreshExpiresAt,
            session.Id);
        var history = LoginHistory.Record(
            accountId,
            ip,
            LoginResult.Success,
            userAgent: userAgent,
            appId: appId,
            clientId: clientId);

        // Persist
        await accountRepository.UpdateAsync(
            accountId,
            account => account.RecordLogin(),
            ct);
        await sessionRepository.AddAsync(session, ct);
        await refreshTokenRepository.AddAsync(token, ct);
        await loginHistoryRepository.AddAsync(history, ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task RotateAsync(
        Guid refreshTokenId,
        Guid jwtId,
        string refreshTokenHash,
        DateTime refreshExpiresAt,
        CancellationToken ct = default)
    {
        Guid accountId = default;
        Guid? sessionId = null;
        await refreshTokenRepository.UpdateAsync(
            refreshTokenId,
            current =>
            {
                current.Revoke(RevocationReason.Superseded);
                accountId = current.AccountId;
                sessionId = current.SessionId;
            },
            ct);

        var next = RefreshToken.Issue(
            accountId,
            jwtId,
            refreshTokenHash,
            refreshExpiresAt,
            sessionId);
        await refreshTokenRepository.AddAsync(next, ct);

        if (sessionId is { } id)
            await sessionRepository.UpdateRangeAsync(
                x => x.Id == id,
                session => session.RefreshActivity(),
                ct);

        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task RevokeAsync(
        string refreshTokenHash,
        RevocationReason reason,
        CancellationToken ct = default)
    {
        Guid? sessionId = null;
        var found = await refreshTokenRepository.UpdateRangeAsync(
            x => x.TokenHash == refreshTokenHash,
            token =>
            {
                token.Revoke(reason);
                sessionId = token.SessionId;
            },
            ct);
        if (found == 0) return;

        if (sessionId is { } id)
            await sessionRepository.UpdateRangeAsync(
                x => x.Id == id,
                session => session.Revoke(reason),
                ct);

        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task RevokeAllAsync(
        Guid accountId,
        RevocationReason reason,
        CancellationToken ct = default)
    {
        await refreshTokenRepository.UpdateRangeAsync(
            x => x.AccountId == accountId && !x.IsRevoked,
            token => token.Revoke(reason),
            ct);
        await sessionRepository.UpdateRangeAsync(
            x => x.AccountId == accountId && x.Status == SessionStatus.Active,
            session => session.Revoke(reason),
            ct);

        await unitOfWork.SaveChangesAsync(ct);
    }
}
