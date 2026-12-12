using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Roles;

namespace NovaCore.Accounts.Application.Features.Auth.Roles.Commands.DeleteRole;

public sealed class DeleteRoleHandler(IRoleWriteService roleWriteService) : ICommandHandler<DeleteRoleCommand>
{
    public Task Handle(
        DeleteRoleCommand request,
        CancellationToken ct = default) => roleWriteService.DeleteAsync(request.Id, ct);
}
