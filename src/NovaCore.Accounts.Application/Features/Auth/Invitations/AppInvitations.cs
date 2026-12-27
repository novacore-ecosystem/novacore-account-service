using NovaCore.Accounts.Domain.Auth.Accounts;

namespace NovaCore.Accounts.Application.Features.Auth.Invitations;

/// <summary>
/// Keeps the app links that wait for an invitation to be accepted
/// </summary>
public sealed class AppInvitations(
    IAccountAppReadService readService,
    IAccountAppWriteService writeService)
{
    /// <summary>
    /// Makes the apps the account cannot use yet wait for the invitation
    /// </summary>
    /// <remarks>
    /// Active and disabled links are left alone. New links are staged; the caller commits.
    /// </remarks>
    /// <param name="accountId">Account id</param>
    /// <param name="appIds">Apps of the invitation</param>
    /// <param name="tokenHash">Hash of the invitation token</param>
    /// <param name="expiresAt">End of validity of the token</param>
    /// <returns>Number of links that wait for this invitation</returns>
    public async Task<int> LinkAsync(
        Guid accountId,
        IReadOnlyCollection<Guid> appIds,
        string tokenHash,
        DateTime expiresAt,
        CancellationToken ct = default)
    {
        var count = 0;

        foreach (var appId in appIds)
        {
            var link = await readService.FindAsync(accountId, appId, ct);
            if (link is null)
            {
                var invited = AccountApp.CreateInvited(
                    accountId,
                    appId,
                    tokenHash,
                    expiresAt);
                await writeService.AddAsync(invited, ct);
            }
            else if (link.CanResend())
            {
                await writeService.ResendCodeAsync(
                    link.Id,
                    tokenHash,
                    expiresAt,
                    ct);
            }
            else
            {
                continue;
            }

            count++;
        }

        return count;
    }

    /// <summary>
    /// Moves every waiting link to a new token
    /// </summary>
    /// <param name="accountId">Account id</param>
    /// <param name="tokenHash">Hash of the new token</param>
    /// <param name="expiresAt">End of validity of the token</param>
    /// <returns>App of one waiting link, or null when there is none</returns>
    public async Task<Guid?> ReissueAsync(
        Guid accountId,
        string tokenHash,
        DateTime expiresAt,
        CancellationToken ct = default)
    {
        var links = await readService.ListPendingAsync(accountId, ct);

        foreach (var link in links)
        {
            await writeService.ResendCodeAsync(
                link.Id,
                tokenHash,
                expiresAt,
                ct);
        }

        return links.FirstOrDefault()?.AppId;
    }

    /// <summary>
    /// Activates the waiting links that carry the token
    /// </summary>
    /// <param name="accountId">Account id</param>
    /// <param name="tokenHash">Hash of the token entered</param>
    /// <param name="passwordHash">Password for these apps; null keeps the current one</param>
    /// <returns>Number of links that became active</returns>
    public async Task<int> AcceptAsync(
        Guid accountId,
        string tokenHash,
        string? passwordHash,
        CancellationToken ct = default)
    {
        var links = await readService.ListPendingAsync(accountId, ct);
        var count = 0;

        foreach (var link in links.Where(x => x.VerificationCodeHash == tokenHash))
        {
            var isAccepted = await writeService.AcceptInvitationAsync(
                link.Id,
                tokenHash,
                passwordHash,
                ct);
            if (isAccepted)
                count++;
        }

        return count;
    }
}
