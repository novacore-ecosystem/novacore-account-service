using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Roles;
using NovaCore.BuildingBlock.Domain.ValueObjects;

namespace NovaCore.Accounts.Application.Features.Auth.Roles.Commands.TranslateRole;

public sealed class TranslateRoleHandler(
    IRoleWriteService roleWriteService) : ICommandHandler<TranslateRoleCommand>
{
    public async Task Handle(
        TranslateRoleCommand request,
        CancellationToken ct = default)
    {
        var language = LanguageCode.Create(request.LanguageCode);

        await roleWriteService.TranslateAsync(
            request.Id,
            language,
            request.DisplayName,
            request.Description,
            ct);
    }
}
