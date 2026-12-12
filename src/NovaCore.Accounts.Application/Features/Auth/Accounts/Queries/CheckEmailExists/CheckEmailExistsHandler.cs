using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;

namespace NovaCore.Accounts.Application.Features.Auth.Accounts.Queries.CheckEmailExists;

public sealed class CheckEmailExistsHandler(IAccountReadService accountReadService) : IQueryHandler<CheckEmailExistsQuery, Guid?>
{
    public Task<Guid?> Handle(
        CheckEmailExistsQuery request,
        CancellationToken ct = default) => accountReadService.FindIdByEmailAsync(request.Email, ct);
}
