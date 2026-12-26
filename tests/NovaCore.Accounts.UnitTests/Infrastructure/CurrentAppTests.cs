using Microsoft.AspNetCore.Http;

using NovaCore.Accounts.Application.Abstractions.Settings;
using NovaCore.Accounts.Infrastructure.Settings;
using NovaCore.BuildingBlock.SharedKernel.Constants;

namespace NovaCore.Accounts.UnitTests.Infrastructure;

public sealed class CurrentAppTests
{
    private readonly IClientSettingsReader _settings = Substitute.For<IClientSettingsReader>();
    private readonly IHttpContextAccessor _accessor = Substitute.For<IHttpContextAccessor>();

    private CurrentApp Create(string? clientKey)
    {
        var context = new DefaultHttpContext();
        if (clientKey is not null)
            context.Request.Headers[HeaderKeyConstant.TenantClientKey] = clientKey;
        _accessor.HttpContext.Returns(context);

        return new CurrentApp(_accessor, _settings);
    }

    [Fact]
    public async Task ClientKeyOfAnApp_ReturnsItsAppId()
    {
        var appId = Guid.NewGuid();
        _settings
            .GetAsync("key", Arg.Any<CancellationToken>())
            .Returns(new ClientSettings("v1", null, AppId: appId));

        (await Create("key").GetAppIdAsync()).ShouldBe(appId);
    }

    [Fact]
    public async Task NoHeader_ReturnsNull()
    {
        (await Create(null).GetAppIdAsync()).ShouldBeNull();
        await _settings.DidNotReceiveWithAnyArgs().GetAsync(default, default);
    }

    [Fact]
    public async Task SecondCall_DoesNotReadTheSettingsAgain()
    {
        _settings
            .GetAsync("key", Arg.Any<CancellationToken>())
            .Returns(new ClientSettings("v1", null, AppId: Guid.NewGuid()));
        var app = Create("key");

        await app.GetAppIdAsync();
        await app.GetAppIdAsync();

        await _settings.Received(1).GetAsync("key", Arg.Any<CancellationToken>());
    }
}
