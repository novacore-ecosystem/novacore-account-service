using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Roles;
using NovaCore.Accounts.Application.Features.Auth.Invitations.DTOs;
using NovaCore.Accounts.Domain.Auth.Accounts;
using NovaCore.Accounts.Domain.Auth.Constants;
using NovaCore.Accounts.Domain.Auth.Enums;
using NovaCore.BuildingBlock.Domain.ValueObjects;

namespace NovaCore.Accounts.Application.Features.Auth.Invitations.Queries.CheckAdminEmail;

public sealed class CheckAdminEmailHandler(
    IAccountReadService accountReadService,
    IRoleReadService roleReadService) : IQueryHandler<CheckAdminEmailQuery, AdminEmailState>
{
    public async Task<AdminEmailState> Handle(
        CheckAdminEmailQuery request,
        CancellationToken ct = default)
    {
        var email = Email.Create(request.Email.Trim().ToLowerInvariant());
        var username = Account.NormalizeUsername(email.Value);

        var exists = await accountReadService.ExistsAsync(
            username,
            email.Value,
            ct);
        if (!exists) return AdminEmailState.Available;

        var account = await accountReadService.FindByLoginAsync(username, ct);
        if (account is null) return AdminEmailState.Taken;

        var roleId = await roleReadService.FindIdByCodeAsync(
            request.AppId,
            StaticRoleCodes.SystemAdmin,
            ct);
        var roles = await accountReadService.GetRolesAsync(account.Id, ct);
        var isAdmin = roles.Any(x => x.Id == roleId);
        if (!isAdmin) return AdminEmailState.Taken;

        return account.Status == AccountStatus.Invited
            ? AdminEmailState.Invited
            : AdminEmailState.Admin;
    }
}
