using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.Accounts.Application.Abstractions.Security;
using NovaCore.Accounts.Domain.Auth.Enums;

namespace NovaCore.Accounts.Application.Features.Auth.Authentication.Commands.Logout;

public sealed class LogoutHandler(
    ISessionWriteService sessionWriteService,
    IRefreshTokenFactory refreshTokenFactory) : ICommandHandler<LogoutCommand>
{
    public Task Handle(
        LogoutCommand request,
        CancellationToken ct = default) => sessionWriteService.RevokeAsync(
            refreshTokenFactory.Hash(request.RefreshToken),
            RevocationReason.UserLogout,
            ct);
}
