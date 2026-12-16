using Grpc.Core;

using NovaCore.Accounts.Application.Features.Auth.Accounts.Queries.CheckEmailExists;
using NovaCore.Accounts.Application.Features.Auth.Accounts.Queries.GetUserRoles;
using NovaCore.BuildingBlock.Contract.Grpc.Accounts.V1;

namespace NovaCore.Accounts.API.GrpcServices;

public sealed class AccountGrpcServiceImpl(
    ISender sender) : AccountGrpcService.AccountGrpcServiceBase
{
    public override async Task<GetUserRolesResponse> GetUserRoles(
        GetUserRolesRequest request,
        ServerCallContext context)
    {
        var response = new GetUserRolesResponse();
        if (!Guid.TryParse(request.UserId, out var userId)) return response;

        var query = new GetUserRolesQuery(userId);
        var roles = await sender.Send(query, context.CancellationToken);
        response.Roles.AddRange(roles);

        return response;
    }

    public override async Task<CheckEmailExistsResponse> CheckEmailExists(
        CheckEmailExistsRequest request,
        ServerCallContext context)
    {
        var query = new CheckEmailExistsQuery(request.Email);
        var id = await sender.Send(query, context.CancellationToken);

        return new CheckEmailExistsResponse
        {
            Exists = id is not null,
            UserId = id?.ToString() ?? string.Empty,
        };
    }
}
