using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.Accounts.Application.Abstractions.Settings;
using NovaCore.BuildingBlock.Application.Abstractions.Security;

using ValidationException = NovaCore.BuildingBlock.Application.Exceptions.ValidationException;

namespace NovaCore.Accounts.Application.Features.Auth.AppLinks.Commands.ChangeAppPassword;

public sealed class ChangeAppPasswordHandler(
    ICurrentUserService currentUser,
    IAccountAppReadService accountAppReadService,
    IAccountAppWriteService accountAppWriteService,
    IClientSettingsReader clientSettingsReader,
    IPasswordService passwordService) : ICommandHandler<ChangeAppPasswordCommand>
{
    public async Task Handle(
        ChangeAppPasswordCommand request,
        CancellationToken ct = default)
    {
        var accountId = currentUser.GetUserId()
            ?? throw new UnauthorizedException();

        var settings = await clientSettingsReader.GetAsync(
            request.ClientKey,
            ct);
        var appId = settings.AppId
            ?? throw new ValidationException("ClientKey", "A client key is required.");

        var link = await accountAppReadService.FindAsync(
            accountId,
            appId,
            ct)
            ?? throw new NotFoundException("AccountApp", appId);

        if (request.NewPassword is null)
        {
            await accountAppWriteService.ClearPasswordAsync(link.Id, ct);
            return;
        }

        var passwordHash = passwordService.Hash(request.NewPassword);

        await accountAppWriteService.SetPasswordAsync(
            link.Id,
            passwordHash,
            ct);
    }
}
