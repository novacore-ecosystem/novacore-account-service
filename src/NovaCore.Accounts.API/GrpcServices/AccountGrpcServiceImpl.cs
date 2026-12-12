using Grpc.Core;

using NovaCore.Accounts.Application.Features.Auth.Accounts.Queries.CheckEmailExists;
using NovaCore.Accounts.Application.Features.Auth.Accounts.Queries.GetUserRoles;
using NovaCore.BuildingBlock.Contract.Grpc.Accounts.V1;

namespace NovaCore.Accounts.API.GrpcServices;

public sealed class AccountGrpcServiceImpl(ISender sender) : AccountGrpcService.AccountGrpcServiceBase
{
    public override async Task<GetUserRolesResponse> GetUserRoles(
        GetUserRolesRequest request,
        ServerCallContext context)
    {
        var response = new GetUserRolesResponse();

        if (!Guid.TryParse(request.UserId, out var userId)) return response;

        var roles = await sender.Send(new GetUserRolesQuery(userId), context.CancellationToken);
        response.Roles.AddRange(roles);

        return response;
    }

    public override async Task<CheckEmailExistsResponse> CheckEmailExists(
        CheckEmailExistsRequest request,
        ServerCallContext context)
    {
        var id = await sender.Send(new CheckEmailExistsQuery(request.Email), context.CancellationToken);

        return new CheckEmailExistsResponse
        {
            Exists = id is not null,
            UserId = id?.ToString() ?? string.Empty,
        };
    }
}
