using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.Accounts.Domain.Auth.Enums;
using NovaCore.Accounts.Persistence.Engine;
using NovaCore.BuildingBlock.Persistence;

namespace NovaCore.Accounts.Persistence.Contexts.Auth.Accounts.Write;

public sealed class SessionWriteService(
    AccountsDbContext dbContext) : ISessionWriteService, IPersistenceService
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
        dbContext.LoginHistories.Add(LoginHistory.Record(
            accountId,
            IpAddress.Create(ipAddress),
            result,
            userAgent: userAgent,
            appId: appId,
            clientId: clientId));

        await dbContext.SaveChangesAsync(ct);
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
        var account = await dbContext.Accounts.FirstAsync(
            x => x.Id == accountId,
            ct);
        var ip = IpAddress.Create(ipAddress);
        var session = Session.Start(
            accountId,
            ip,
            refreshExpiresAt,
            userAgent: userAgent,
            appId: appId,
            clientId: clientId);

        account.RecordLogin();
        dbContext.Sessions.Add(session);
        dbContext.RefreshTokens.Add(RefreshToken.Issue(
            accountId,
            jwtId,
            refreshTokenHash,
            refreshExpiresAt,
            session.Id));
        dbContext.LoginHistories.Add(LoginHistory.Record(
            accountId,
            ip,
            LoginResult.Success,
            userAgent: userAgent,
            appId: appId,
            clientId: clientId));

        await dbContext.SaveChangesAsync(ct);
    }

    public async Task RotateAsync(
        Guid refreshTokenId,
        Guid jwtId,
        string refreshTokenHash,
        DateTime refreshExpiresAt,
        CancellationToken ct = default)
    {
        var current = await dbContext.RefreshTokens.FirstAsync(
            x => x.Id == refreshTokenId,
            ct);
        current.Revoke(RevocationReason.Superseded);
        dbContext.RefreshTokens.Add(RefreshToken.Issue(
            current.AccountId,
            jwtId,
            refreshTokenHash,
            refreshExpiresAt,
            current.SessionId));

        if (current.SessionId is { } sessionId)
        {
            var session = await dbContext.Sessions.FirstOrDefaultAsync(
                x => x.Id == sessionId,
                ct);
            session?.RefreshActivity();
        }

        await dbContext.SaveChangesAsync(ct);
    }

    public async Task RevokeAsync(
        string refreshTokenHash,
        RevocationReason reason,
        CancellationToken ct = default)
    {
        var token = await dbContext.RefreshTokens.FirstOrDefaultAsync(
            x => x.TokenHash == refreshTokenHash,
            ct);
        if (token is null) return;

        token.Revoke(reason);

        if (token.SessionId is { } sessionId)
        {
            var session = await dbContext.Sessions.FirstOrDefaultAsync(
                x => x.Id == sessionId,
                ct);
            session?.Revoke(reason);
        }

        await dbContext.SaveChangesAsync(ct);
    }

    public async Task RevokeAllAsync(
        Guid accountId,
        RevocationReason reason,
        CancellationToken ct = default)
    {
        var tokens = await dbContext.RefreshTokens
            .Where(x => x.AccountId == accountId && !x.IsRevoked)
            .ToListAsync(ct);
        var sessions = await dbContext.Sessions
            .Where(x => x.AccountId == accountId && x.Status == SessionStatus.Active)
            .ToListAsync(ct);

        foreach (var token in tokens)
            token.Revoke(reason);

        foreach (var session in sessions)
            session.Revoke(reason);

        await dbContext.SaveChangesAsync(ct);
    }
}
