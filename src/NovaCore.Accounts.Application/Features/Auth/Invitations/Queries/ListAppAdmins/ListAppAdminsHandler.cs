using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Roles;
using NovaCore.Accounts.Application.Features.Auth.Invitations.DTOs;
using NovaCore.Accounts.Domain.Auth.Constants;

namespace NovaCore.Accounts.Application.Features.Auth.Invitations.Queries.ListAppAdmins;

public sealed class ListAppAdminsHandler(
    IAccountReadService accountReadService,
    IRoleReadService roleReadService) : IQueryHandler<ListAppAdminsQuery, AppAdminDto[]>
{
    public async Task<AppAdminDto[]> Handle(
        ListAppAdminsQuery request,
        CancellationToken ct = default)
    {
        var roleId = await roleReadService.FindIdByCodeAsync(
            request.AppId,
            StaticRoleCodes.SystemAdmin,
            ct);
        if (roleId is null) return [];

        return await accountReadService.GetRoleMembersAsync(roleId.Value, ct);
    }
}
