using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Roles;
using NovaCore.Accounts.Application.Features.Auth.Registration.Commands.Register;
using NovaCore.Accounts.Domain.Users;

namespace NovaCore.Accounts.UnitTests.Application.Features.Auth.Registration;

public sealed class RegisterHandlerTests
{
    private readonly IAccountReadService _accountReads = Substitute.For<IAccountReadService>();
    private readonly IAccountWriteService _accountWrites = Substitute.For<IAccountWriteService>();
    private readonly IUserWriteService _userWrites = Substitute.For<IUserWriteService>();
    private readonly IRoleReadService _roles = Substitute.For<IRoleReadService>();
    private readonly IPasswordService _passwords = Substitute.For<IPasswordService>();
    private readonly IClientSettingsReader _settings = Substitute.For<IClientSettingsReader>();
    private readonly IEmailVerificationService _verification = Substitute.For<IEmailVerificationService>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly RegisterHandler _handler;

    public RegisterHandlerTests()
    {
        _passwords.Hash("password1").Returns("hashed");
        _settings
            .GetAsync(Arg.Any<string?>(), Arg.Any<CancellationToken>())
            .Returns(ClientSettings.Default);
        _verification.NewCode().Returns("123456");
        _verification.HashCode("123456").Returns("code-hash");
        _unitOfWork
            .ExecuteTransactionAsync(
                Arg.Any<Func<Task>>(),
                Arg.Any<Func<Task>?>(),
                Arg.Any<CancellationToken>())
            .Returns(async call =>
            {
                await call.ArgAt<Func<Task>>(0)();
                return true;
            });

        _handler = new RegisterHandler(
            _accountReads,
            _accountWrites,
            _userWrites,
            _roles,
            _passwords,
            Substitute.For<IAccountAppWriteService>(),
            _settings,
            _verification,
            Microsoft.Extensions.Options.Options.Create(new AuthSettings()),
            TimeProvider.System,
            _unitOfWork);
    }

    private static RegisterCommand Command(
        string? firstName = "Jane",
        string? lastName = "Doe",
        string? phoneNumber = null) => new(
        " Jane ",
        "Jane@Mail.com",
        "password1",
        null,
        firstName,
        null,
        lastName,
        phoneNumber,
        null);

    [Fact]
    public async Task Handle_TakenName_ThrowsConflict()
    {
        _accountReads
            .ExistsAsync(
                "jane",
                "Jane@Mail.com",
                Arg.Any<CancellationToken>())
            .Returns(true);

        await Should.ThrowAsync<ConflictException>(() => _handler.Handle(Command()));
    }

    [Fact]
    public async Task Handle_Valid_AddsAccountAndUserWithSameId()
    {
        var roleId = Guid.CreateVersion7();
        _roles
            .FindDefaultIdsAsync(Arg.Any<CancellationToken>())
            .Returns([roleId]);

        var id = await _handler.Handle(Command());

        await _accountWrites.Received(1).AddAsync(
            Arg.Is<Account>(x => x!.Id == id
                && x.Username == "jane"
                && x.Email.Value == "jane@mail.com"
                && x.PasswordHash == "hashed"
                && x.Roles.Any(r => r.RoleId == roleId)),
            Arg.Any<CancellationToken>());
        await _userWrites.Received(1).AddAsync(
            Arg.Is<User>(x => x!.Id == id && x.DisplayName == "Jane Doe"),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithoutName_UsesUsernameAndLeavesProfileIncomplete()
    {
        _roles
            .FindDefaultIdsAsync(Arg.Any<CancellationToken>())
            .Returns([Guid.CreateVersion7()]);

        await _handler.Handle(Command(null, null));

        await _userWrites.Received(1).AddAsync(
            Arg.Is<User>(x => x!.DisplayName == "jane" && !x.IsProfileCompleted),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithPhone_StoresPrimaryPhone()
    {
        _roles
            .FindDefaultIdsAsync(Arg.Any<CancellationToken>())
            .Returns([Guid.CreateVersion7()]);

        await _handler.Handle(Command(phoneNumber: " +84901234567 "));

        await _userWrites.Received(1).AddAsync(
            Arg.Is<User>(x => x!.Contacts.Any(c => c.Value == "+84901234567" && c.IsPrimary)),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_AppWithRoles_GivesThoseInsteadOfTheGlobalDefault()
    {
        var appId = Guid.CreateVersion7();
        var appRole = Guid.CreateVersion7();
        _settings
            .GetAsync(Arg.Any<string?>(), Arg.Any<CancellationToken>())
            .Returns(new ClientSettings("v1", null, appId));
        _roles
            .FindAppDefaultIdsAsync(appId, Arg.Any<CancellationToken>())
            .Returns([appRole]);
        _roles
            .FindDefaultIdsAsync(Arg.Any<CancellationToken>())
            .Returns([Guid.CreateVersion7()]);

        await _handler.Handle(Command());

        await _accountWrites.Received(1).AddAsync(
            Arg.Is<Account>(x => x!.Roles.Count == 1
                && x.Roles.Any(r => r.RoleId == appRole)),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_AppWithoutRoles_FallsBackToTheGlobalDefault()
    {
        var appId = Guid.CreateVersion7();
        var globalRole = Guid.CreateVersion7();
        _settings
            .GetAsync(Arg.Any<string?>(), Arg.Any<CancellationToken>())
            .Returns(new ClientSettings("v1", null, appId));
        _roles
            .FindAppDefaultIdsAsync(appId, Arg.Any<CancellationToken>())
            .Returns([]);
        _roles
            .FindDefaultIdsAsync(Arg.Any<CancellationToken>())
            .Returns([globalRole]);

        await _handler.Handle(Command());

        await _accountWrites.Received(1).AddAsync(
            Arg.Is<Account>(x => x!.Roles.Any(r => r.RoleId == globalRole)),
            Arg.Any<CancellationToken>());
    }
}
