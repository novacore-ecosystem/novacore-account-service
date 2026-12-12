using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Roles;
using NovaCore.Accounts.Domain.Auth.Roles;
using NovaCore.Accounts.Domain.Auth.ValueObjects;

namespace NovaCore.Accounts.Application.Features.Auth.Roles.Commands.CreateRole;

public sealed class CreateRoleHandler(
    IRoleReadService roleReadService,
    IRoleWriteService roleWriteService) : ICommandHandler<CreateRoleCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateRoleCommand request,
        CancellationToken ct = default)
    {
        var code = RoleCode.Create(request.Code);

        if (await roleReadService.FindIdByCodeAsync(code.Value, ct) is not null)
            throw new ConflictException($"Role \"{code.Value}\" already exists.");

        var role = Role.Create(
            request.Name,
            code,
            request.Description);

        await roleWriteService.AddAsync(role, ct);

        return role.Id;
    }
}
