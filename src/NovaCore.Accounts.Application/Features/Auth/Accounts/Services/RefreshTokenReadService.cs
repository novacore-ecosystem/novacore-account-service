using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.Accounts.Domain.Auth.Accounts;
using NovaCore.BuildingBlock.Application.Abstractions.Services;

namespace NovaCore.Accounts.Application.Features.Auth.Accounts.Services;

public sealed class RefreshTokenReadService(
    IRefreshTokenRepository repository) : IRefreshTokenReadService, IAppService
{
    public async Task<RefreshToken?> FindByHashAsync(
        string hash,
        CancellationToken ct = default)
    {
        return await repository.GetAsync(x => x.TokenHash == hash, ct);
    }
}
