using Grpc.Core;

using NovaCore.Accounts.API.GrpcServices.Provisioning;
using NovaCore.Accounts.Application.Features.Auth.Invitations.Commands.CreateFirstAdmin;
using NovaCore.Accounts.Application.Features.Auth.Roles.Commands.SeedAppRoles;
using NovaCore.Accounts.Infrastructure.Tenancy;

namespace NovaCore.Accounts.API.GrpcServices;

/// <summary>
/// Lets the tenant service prepare the roles and the first admin account of a tenant app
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

    public override async Task<CreateFirstAdminResponse> CreateFirstAdmin(
        CreateFirstAdminRequest request,
        ServerCallContext context)
    {
        var tenantId = ParseId(request.TenantId, nameof(request.TenantId));
        var appId = ParseId(request.AppId, nameof(request.AppId));

        var command = new CreateFirstAdminCommand(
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

        return new CreateFirstAdminResponse { AccountId = accountId.ToString() };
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
