using NovaCore.Accounts.Application.Abstractions.Persistence.Users;
using NovaCore.Accounts.Application.Features.Users.DTOs;

namespace NovaCore.Accounts.Application.Features.Users.Queries.GetUserById;

public sealed class GetUserByIdHandler(
    IUserReadService userReadService) : IQueryHandler<GetUserByIdQuery, UserDetailDto>
{
    public async Task<UserDetailDto> Handle(
        GetUserByIdQuery request,
        CancellationToken ct = default)
    {
        return await userReadService.GetDetailAsync(request.Id, ct)
            ?? throw new NotFoundException("User", request.Id);
    }
}
