using NovaCore.Accounts.Application.Abstractions.Settings;
using NovaCore.Accounts.Infrastructure.Settings;
using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.BuildingBlock.MultiTenancy.Grpc.ClientSettings;

namespace NovaCore.Accounts.UnitTests.Infrastructure;

public sealed class CachedClientSettingsReaderTests
{
    private readonly IClientSettingsReader<ClientSettings> _block = Substitute.For<IClientSettingsReader<ClientSettings>>();
    private readonly CachedClientSettingsReader _reader;

    public CachedClientSettingsReaderTests()
    {
        _reader = new CachedClientSettingsReader(_block);
    }

    [Fact]
    public async Task BlankKey_ReturnsDefaultWithoutLookup()
    {
        var settings = await _reader.GetAsync("  ");

        settings.ShouldBe(ClientSettings.Default);
        await _block.DidNotReceiveWithAnyArgs().FindAsync(default!, default);
    }

    [Fact]
    public async Task KnownKey_ReturnsTheSettings()
    {
        var expected = new ClientSettings("v1", null, TenantId: Guid.NewGuid());
        _block.FindAsync("key", Arg.Any<CancellationToken>()).Returns(expected);

        (await _reader.GetAsync("key")).ShouldBe(expected);
    }

    [Fact]
    public async Task UnknownKey_IsUnauthorized()
    {
        _block.FindAsync("key", Arg.Any<CancellationToken>()).Returns((ClientSettings?)null);

        await Should.ThrowAsync<UnauthorizedException>(
            () => _reader.GetAsync("key"));
    }
}
