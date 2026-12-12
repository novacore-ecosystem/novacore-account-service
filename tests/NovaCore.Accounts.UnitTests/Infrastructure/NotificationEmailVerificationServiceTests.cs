using Microsoft.Extensions.Options;

using NovaCore.Accounts.Application.Abstractions.Security;
using NovaCore.Accounts.Infrastructure.Verification;
using NovaCore.Accounts.Infrastructure.Verification.Contracts;
using NovaCore.BuildingBlock.Messaging.Outbox.Publishing;

namespace NovaCore.Accounts.UnitTests.Infrastructure;

public sealed class NotificationEmailVerificationServiceTests
{
    private readonly IEventOutbox _outbox = Substitute.For<IEventOutbox>();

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

    private NotificationEmailVerificationService Sut()
        => new(_outbox, Options.Create(new AuthSettings()));
}
