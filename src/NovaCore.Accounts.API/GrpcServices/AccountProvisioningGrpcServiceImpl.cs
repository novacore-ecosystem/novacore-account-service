using Grpc.Core;

using NovaCore.Accounts.API.GrpcServices.Provisioning;
using NovaCore.Accounts.Application.Features.Auth.Invitations.Commands.CreateAppAdmin;
using NovaCore.Accounts.Application.Features.Auth.Invitations.DTOs;
using NovaCore.Accounts.Application.Features.Auth.Invitations.Queries.CheckAdminEmail;
using NovaCore.Accounts.Application.Features.Auth.Invitations.Queries.ListAppAdmins;
using NovaCore.Accounts.Application.Features.Auth.Roles.Commands.SeedAppRoles;
using NovaCore.Accounts.Infrastructure.Tenancy;

namespace NovaCore.Accounts.API.GrpcServices;

/// <summary>
/// Lets the tenant service prepare the roles and the admin accounts of a tenant app
/// </summary>
public sealed class AccountProvisioningGrpcServiceImpl(
    ITenantRunner tenantRunner) : AccountProvisioningGrpcService.AccountProvisioningGrpcServiceBase
{
    public override async Task<SeedAppRolesResponse> SeedAppRoles(
        SeedAppRolesRequest request,
        ServerCallContext context)
    {
        var tenantId = ParseId(request.TenantId, nameof(request.TenantId));
        var appId = ParseId(request.AppId, nameof(request.AppId));

        var command = new SeedAppRolesCommand(appId);
        await tenantRunner.RunAsync(
            tenantId,
            (services, token) => services
                .GetRequiredService<ISender>()
                .Send(command, token),
            context.CancellationToken);

        return new SeedAppRolesResponse();
    }

    public override async Task<CreateAdminResponse> CreateAdmin(
        CreateAdminRequest request,
        ServerCallContext context)
    {
        var tenantId = ParseId(request.TenantId, nameof(request.TenantId));
        var appId = ParseId(request.AppId, nameof(request.AppId));

        var command = new CreateAppAdminCommand(
            appId,
            request.Email,
            request.Name);
        var accountId = Guid.Empty;
        await tenantRunner.RunAsync(
            tenantId,
            async (services, token) => accountId = await services
                .GetRequiredService<ISender>()
                .Send(command, token),
            context.CancellationToken);

        return new CreateAdminResponse { AccountId = accountId.ToString() };
    }

    public override async Task<ListAdminsResponse> ListAdmins(
        ListAdminsRequest request,
        ServerCallContext context)
    {
        var tenantId = ParseId(request.TenantId, nameof(request.TenantId));
        var appId = ParseId(request.AppId, nameof(request.AppId));

        var query = new ListAppAdminsQuery(appId);
        AppAdminDto[] admins = [];
        await tenantRunner.RunAsync(
            tenantId,
            async (services, token) => admins = await services
                .GetRequiredService<ISender>()
                .Send(query, token),
            context.CancellationToken);

        var items = admins.Select(x => new AdminAccount
        {
            AccountId = x.Id.ToString(),
            Email = x.Email,
            Name = x.Name,
            Status = x.Status.ToString(),
        });
        var response = new ListAdminsResponse();
        response.Admins.AddRange(items);

        return response;
    }

    public override async Task<CheckAdminEmailResponse> CheckAdminEmail(
        CheckAdminEmailRequest request,
        ServerCallContext context)
    {
        var tenantId = ParseId(request.TenantId, nameof(request.TenantId));
        var appId = ParseId(request.AppId, nameof(request.AppId));

        var query = new CheckAdminEmailQuery(appId, request.Email);
        var state = AdminEmailState.Available;
        await tenantRunner.RunAsync(
            tenantId,
            async (services, token) => state = await services
                .GetRequiredService<ISender>()
                .Send(query, token),
            context.CancellationToken);

        return new CheckAdminEmailResponse { State = state.ToString() };
    }

    private static Guid ParseId(
        string value,
        string name)
        => Guid.TryParse(value, out var id)
            ? id
            : throw new RpcException(new Status(
                StatusCode.InvalidArgument,
                $"{name} is not a valid id"));
}
