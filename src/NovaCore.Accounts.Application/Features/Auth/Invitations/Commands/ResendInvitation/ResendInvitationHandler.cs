using Microsoft.Extensions.Options;

using NovaCore.Accounts.Application.Abstractions.Security;
using NovaCore.Accounts.Application.Abstractions.Verification;
using NovaCore.Accounts.Domain.Auth.Enums;

namespace NovaCore.Accounts.Application.Features.Auth.Invitations.Commands.ResendInvitation;

public sealed class ResendInvitationHandler(
    IAccountReadService accountReadService,
    IAccountWriteService accountWriteService,
    IEmailVerificationService emailVerificationService,
    IInvitationSender invitationSender,
    AppInvitations appInvitations,
    IOptions<AuthSettings> options,
    TimeProvider timeProvider) : ICommandHandler<ResendInvitationCommand>
{
    private readonly AuthSettings _settings = options.Value;

    public async Task Handle(
        ResendInvitationCommand request,
        CancellationToken ct = default)
    {
        var account = await accountReadService.FindByIdAsync(request.Id, ct)
            ?? throw new NotFoundException("Account", request.Id);
        if (account.Status != AccountStatus.Invited)
            throw new ConflictException("Only invited members can get a new invitation.");

        var token = invitationSender.NewToken();
        var tokenHash = emailVerificationService.HashCode(token);
        var expiresAt = timeProvider.GetUtcNow().UtcDateTime.Add(_settings.InvitationLifetime);

        await accountWriteService.IssueEmailVerificationAsync(
            account.Id,
            tokenHash,
            expiresAt,
            ct);
        var appId = await appInvitations.ReissueAsync(
            account.Id,
            tokenHash,
            expiresAt,
            ct);

        var message = new InvitationMessage(
            account.Id,
            account.Email.Value,
            token,
            appId,
            HasAccount: false);
        await invitationSender.SendAsync(message, ct);
    }
}
