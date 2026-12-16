using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Roles;
using NovaCore.Accounts.Application.Abstractions.Persistence.Users;
using NovaCore.Accounts.Application.Abstractions.Security;
using NovaCore.Accounts.Application.Abstractions.Settings;
using NovaCore.Accounts.Application.Abstractions.Verification;
using NovaCore.Accounts.Application.Features.Auth.Registration.Commands.Register;
using NovaCore.Accounts.Domain.Auth.Accounts;
using NovaCore.Accounts.Domain.Auth.Enums;
using NovaCore.BuildingBlock.Application.Abstractions.Persistence;
using NovaCore.BuildingBlock.Application.Abstractions.Security;

using ValidationException = NovaCore.BuildingBlock.Application.Exceptions.ValidationException;

namespace NovaCore.Accounts.UnitTests.Application.Features.Auth.Registration;

public sealed class RegisterSettingsTests
{
    private readonly IAccountWriteService _accountWrites = Substitute.For<IAccountWriteService>();
    private readonly IClientSettingsReader _settings = Substitute.For<IClientSettingsReader>();
    private readonly IEmailVerificationService _verification = Substitute.For<IEmailVerificationService>();
    private readonly RegisterHandler _handler;

    public RegisterSettingsTests()
    {
        var roles = Substitute.For<IRoleReadService>();
        roles
            .FindDefaultIdsAsync(Arg.Any<CancellationToken>())
            .Returns([Guid.CreateVersion7()]);
        var passwords = Substitute.For<IPasswordService>();
        passwords.Hash(Arg.Any<string>()).Returns("hashed");
        var unitOfWork = Substitute.For<IUnitOfWork>();
        unitOfWork
            .ExecuteTransactionAsync(
                Arg.Any<Func<Task>>(),
                Arg.Any<Func<Task>?>(),
                Arg.Any<CancellationToken>())
            .Returns(async call =>
            {
                await call.ArgAt<Func<Task>>(0)();
                return true;
            });
        _verification.NewCode().Returns("123456");
        _verification.HashCode("123456").Returns("code-hash");

        _handler = new RegisterHandler(
            Substitute.For<IAccountReadService>(),
            _accountWrites,
            Substitute.For<IUserWriteService>(),
            roles,
            passwords,
            Substitute.For<IAccountAppWriteService>(),
            _settings,
            _verification,
            Microsoft.Extensions.Options.Options.Create(new AuthSettings()),
            TimeProvider.System,
            unitOfWork);
    }

    private static RegisterCommand Command(
        string? displayName = null,
        string? phoneNumber = null) => new(
        "jane",
        "jane@mail.com",
        "password1",
        displayName,
        null,
        null,
        null,
        phoneNumber,
        "key");

    private void Settings(RegistrationSettings registration)
        => _settings
            .GetAsync("key", Arg.Any<CancellationToken>())
            .Returns(new ClientSettings("1", registration));

    [Fact]
    public async Task Handle_RequiredDisplayNameMissing_ThrowsValidation()
    {
        Settings(
            new RegistrationSettings(
                null,
                new RegistrationFields(new FieldRule(true, null), null)));

        await Should.ThrowAsync<ValidationException>(() => _handler.Handle(Command()));
    }

    [Fact]
    public async Task Handle_RequiredAfterSignIn_DoesNotBlockRegistration()
    {
        Settings(
            new RegistrationSettings(
                null,
                new RegistrationFields(
                    null,
                    new FieldRule(true, FieldTiming.AfterSignIn))));

        await Should.NotThrowAsync(() => _handler.Handle(Command()));
    }

    [Fact]
    public async Task Handle_RequireApproval_CreatesPendingAccount()
    {
        Settings(new RegistrationSettings(true, null));

        await _handler.Handle(Command());

        await _accountWrites.Received(1).AddAsync(
            Arg.Is<Account>(x => x!.Status == AccountStatus.PendingApproval && !x.EmailConfirmed),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_Valid_StoresCodeHashAndSendsCode()
    {
        Settings(new RegistrationSettings(null, null));

        await _handler.Handle(Command());

        await _accountWrites.Received(1).AddAsync(
            Arg.Is<Account>(x => x!.EmailVerificationCodeHash == "code-hash"),
            Arg.Any<CancellationToken>());
        await _verification
            .Received(1)
            .SendAsync(
                "jane@mail.com",
                "123456",
                Arg.Any<CancellationToken>());
    }
}
