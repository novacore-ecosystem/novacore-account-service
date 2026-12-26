using Microsoft.Extensions.DependencyInjection;

using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.Accounts.Application.Abstractions.Settings;
using NovaCore.Accounts.Infrastructure.Security;
using NovaCore.BuildingBlock.Caching;
using NovaCore.BuildingBlock.MultiTenancy.Context;
using NovaCore.BuildingBlock.MultiTenancy.Models;
using NovaCore.BuildingBlock.MultiTenancy.Settings;

namespace NovaCore.Accounts.UnitTests.Infrastructure.Security;

public sealed class TokenVersionServiceTests
{
    private readonly ICurrentTenant _tenant = Substitute.For<ICurrentTenant>();
    private readonly ICurrentApp _app = Substitute.For<ICurrentApp>();
    private readonly ITenantSettingReader _settings = Substitute.For<ITenantSettingReader>();
    private readonly ICacheService _cache = Substitute.For<ICacheService>();
    private readonly IAccountReadService _accounts = Substitute.For<IAccountReadService>();
    private readonly Guid _appId = Guid.NewGuid();
    private readonly Guid _accountId = Guid.NewGuid();
    private readonly TokenVersionService _service;

    public TokenVersionServiceTests()
    {
        _tenant.Configuration.Returns(new TenantConfiguration { Key = "acme", Version = 4 });
        _app.GetAppIdAsync(Arg.Any<CancellationToken>()).Returns(_appId);
        _settings
            .GetAsync("acme", Arg.Any<CancellationToken>())
            .Returns(new Dictionary<string, string> { [$"Permissions:{_appId:D}:Version"] = "9" });
        var provider = new ServiceCollection()
            .AddSingleton(_settings)
            .BuildServiceProvider();
        _service = new TokenVersionService(_tenant, _app, provider, _cache, _accounts);
    }

    [Fact]
    public async Task Current_ReadsTenantAndScopeVersions_AndCachesTheAuthVersion()
    {
        _accounts.GetAuthVersionAsync(_accountId, Arg.Any<CancellationToken>()).Returns(6);

        var versions = await _service.CurrentAsync(_accountId);

        versions.ShouldBe(new TokenVersions(_appId, 4, 9, 6));
        await _cache.Received(1).SetAsync(
            Arg.Any<string>(),
            6,
            Arg.Any<TimeSpan?>(),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Current_CachedAuthVersion_SkipsTheDatabase()
    {
        _cache.GetAsync<int?>(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns((int?)8);

        var versions = await _service.CurrentAsync(_accountId);

        versions.Auth.ShouldBe(8);
        await _accounts.DidNotReceiveWithAnyArgs().GetAuthVersionAsync(default, default);
    }

    [Fact]
    public async Task Current_NoApp_HasNoScopeVersion()
    {
        _app.GetAppIdAsync(Arg.Any<CancellationToken>()).Returns((Guid?)null);
        _accounts.GetAuthVersionAsync(_accountId, Arg.Any<CancellationToken>()).Returns(1);

        var versions = await _service.CurrentAsync(_accountId);

        versions.AppScope.ShouldBe(0);
        versions.AppId.ShouldBeNull();
    }
}
