using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Roles;

namespace NovaCore.Accounts.Application.Features.Auth.Roles.Commands.UpdateRole;

public sealed class UpdateRoleHandler(IRoleWriteService roleWriteService) : ICommandHandler<UpdateRoleCommand>
{
    public Task Handle(
        UpdateRoleCommand request,
        CancellationToken ct = default) => roleWriteService.UpdateAsync(
            request.Id,
            role =>
            {
                role.Rename(request.Name);
                role.UpdateDescription(request.Description);
            },
            ct);
}
