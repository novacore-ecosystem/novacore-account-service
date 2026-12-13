using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

using NovaCore.Accounts.Application.Abstractions.Security;
using NovaCore.Accounts.Application.Abstractions.Settings;
using NovaCore.Accounts.Infrastructure.Verification;
using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.BuildingBlock.Contract.Accounts.Events;
using NovaCore.BuildingBlock.Messaging.Outbox.Publishing;

namespace NovaCore.Accounts.UnitTests.Infrastructure;

public sealed class NotificationEmailVerificationServiceTests
{
    private readonly IEventOutbox _outbox = Substitute.For<IEventOutbox>();
    private readonly IHttpContextAccessor _http = Substitute.For<IHttpContextAccessor>();
    private readonly IClientSettingsReader _clients = Substitute.For<IClientSettingsReader>();

    public NotificationEmailVerificationServiceTests()
    {
        _clients
            .GetAsync(Arg.Any<string?>(), Arg.Any<CancellationToken>())
            .Returns(ClientSettings.Default);
    }

    [Fact]
    public void NewCode_IsSixDigits()
    {
        var code = Sut().NewCode();

        code.Length.ShouldBe(6);
        code.ShouldAllBe(x => char.IsDigit(x));
    }

    [Fact]
    public async Task SendAsync_PublishesTheCodeWithItsLifetime()
    {
        await Sut().SendAsync("a@b.c", "000042");

        await _outbox.Received(1).PublishAsync(
            Arg.Is<EmailVerificationCodeRequestedIntegrationEvent>(x =>
                x!.Email == "a@b.c" && x.Code == "000042" && x.ExpiresInMinutes == 15),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SendAsync_NamesTheTenantAndAppOfTheClient()
    {
        var tenantId = Guid.CreateVersion7();
        var appId = Guid.CreateVersion7();
        var client = new ClientSettings(
            "1",
            null,
            appId,
            TenantId: tenantId);
        _clients
            .GetAsync(Arg.Any<string?>(), Arg.Any<CancellationToken>())
            .Returns(client);

        await Sut().SendAsync("a@b.c", "000042");

        await _outbox.Received(1).PublishAsync(
            Arg.Is<EmailVerificationCodeRequestedIntegrationEvent>(x => x!.TenantId == tenantId && x.AppId == appId),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SendAsync_UnknownClient_StillSendsTheCode()
    {
        _clients
            .GetAsync(Arg.Any<string?>(), Arg.Any<CancellationToken>())
            .Returns<ClientSettings>(_ => throw new UnauthorizedException("unknown"));

        await Sut().SendAsync("a@b.c", "000042");

        await _outbox.Received(1).PublishAsync(
            Arg.Is<EmailVerificationCodeRequestedIntegrationEvent>(x => x!.AppId == null),
            Arg.Any<CancellationToken>());
    }

    private NotificationEmailVerificationService Sut()
        => new(
            _outbox,
            _http,
            _clients,
            Options.Create(new AuthSettings()));
}
