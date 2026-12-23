using Microsoft.Extensions.Options;

using NovaCore.Accounts.Application.Abstractions.Settings;
using NovaCore.Accounts.Infrastructure.Settings;

namespace NovaCore.Accounts.UnitTests.Infrastructure;

public sealed class ConfiguredClientSettingsReaderTests
{
    private sealed class InnerReader : IClientSettingsReader
    {
        public int Calls { get; private set; }

        public Task<ClientSettings> GetAsync(
            string? clientKey,
            CancellationToken ct = default)
        {
            Calls++;
            return Task.FromResult(new ClientSettings("v1", null, TenantId: Guid.NewGuid()));
        }
    }

    private static ConfiguredClientSettingsReader Create(
        InnerReader inner,
        string key)
        => new(inner, Options.Create(new RootClientSettings { Key = key }));

    [Fact]
    public async Task Matching_root_key_skips_the_inner_reader()
    {
        var inner = new InnerReader();

        var settings = await Create(inner, "root-key").GetAsync(" root-key ");

        Assert.Null(settings.TenantId);
        Assert.Equal(0, inner.Calls);
    }

    [Fact]
    public async Task Other_key_falls_through_to_the_inner_reader()
    {
        var inner = new InnerReader();

        var settings = await Create(inner, "root-key").GetAsync("tenant-key");

        Assert.NotNull(settings.TenantId);
        Assert.Equal(1, inner.Calls);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Empty_configured_key_never_matches(string configured)
    {
        var inner = new InnerReader();

        await Create(inner, configured).GetAsync("anything");
        await Create(inner, configured).GetAsync(null);

        Assert.Equal(2, inner.Calls);
    }
}
