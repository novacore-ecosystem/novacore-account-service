using Microsoft.Extensions.Options;

using NovaCore.Accounts.Application.Abstractions.Security;
using NovaCore.Accounts.Application.Abstractions.Verification;
using NovaCore.Accounts.Domain.Auth.Enums;

namespace NovaCore.Accounts.Application.Features.Auth.Invitations.Commands.ResendInvitation;

public sealed class ResendInvitationHandler(
    IAccountReadService accountReadService,
    IAccountWriteService accountWriteService,
    IEmailVerificationService emailVerificationService,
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

        var now = timeProvider.GetUtcNow().UtcDateTime;
        var code = emailVerificationService.NewCode();

        await accountWriteService.IssueEmailVerificationAsync(
            account.Id,
            emailVerificationService.HashCode(code),
            now.Add(_settings.InvitationLifetime),
            ct);
        await emailVerificationService.SendAsync(
            account.Email.Value,
            code,
            ct);
    }
}
