using Microsoft.AspNetCore.Http;

using NovaCore.Accounts.Application.Abstractions.Settings;
using NovaCore.BuildingBlock.SharedKernel.Constants;

namespace NovaCore.Accounts.Infrastructure.Settings;

/// <summary>
/// Resolves the app of the current request from its client key header
/// </summary>
/// <remarks>
/// The answer is kept for the rest of the request. No header, or the root client key, means no app.
/// </remarks>
public sealed class CurrentApp(
    IHttpContextAccessor httpContextAccessor,
    IClientSettingsReader settingsReader) : ICurrentApp
{
    private Guid? _appId;
    private bool _isResolved;

    public async Task<Guid?> GetAppIdAsync(CancellationToken ct = default)
    {
        if (_isResolved) return _appId;

        var clientKey = httpContextAccessor.HttpContext?
            .Request
            .Headers[HeaderKeyConstant.TenantClientKey]
            .ToString();
        if (!string.IsNullOrWhiteSpace(clientKey))
        {
            var settings = await settingsReader.GetAsync(clientKey, ct);
            _appId = settings.AppId;
        }

        _isResolved = true;

        return _appId;
    }
}
