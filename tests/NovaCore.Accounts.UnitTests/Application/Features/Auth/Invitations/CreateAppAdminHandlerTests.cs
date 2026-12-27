using NovaCore.Accounts.Application.Features.Auth.Accounts.DTOs;
using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Roles;
using NovaCore.Accounts.Application.Abstractions.Persistence.Users;
using NovaCore.Accounts.Application.Abstractions.Settings;
using NovaCore.Accounts.Application.Abstractions.Verification;
using NovaCore.Accounts.Application.Features.Auth.Invitations;
using NovaCore.Accounts.Application.Features.Auth.Invitations.Commands.CreateAppAdmin;
using NovaCore.Accounts.Domain.Auth.Constants;
using NovaCore.BuildingBlock.Application.Abstractions.Security;

namespace NovaCore.Accounts.UnitTests.Application.Features.Auth.Invitations;

public sealed class CreateAppAdminHandlerTests
{
    private readonly IAccountReadService _reads = Substitute.For<IAccountReadService>();
    private readonly IAccountWriteService _writes = Substitute.For<IAccountWriteService>();
    private readonly IUserWriteService _users = Substitute.For<IUserWriteService>();
    private readonly IRoleReadService _roles = Substitute.For<IRoleReadService>();
    private readonly IPasswordService _passwords = Substitute.For<IPasswordService>();
    private readonly IEmailVerificationService _verification = Substitute.For<IEmailVerificationService>();
    private readonly IInvitationSender _sender = Substitute.For<IInvitationSender>();
    private readonly IAccountAppReadService _linkReads = Substitute.For<IAccountAppReadService>();
    private readonly IAccountAppWriteService _linkWrites = Substitute.For<IAccountAppWriteService>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly Guid _appId = Guid.CreateVersion7();

    public CreateAppAdminHandlerTests()
    {
        _sender.NewToken().Returns("123456");
        _linkReads
            .ListPendingAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
            .Returns([]);
        _verification
            .HashCode(Arg.Any<string>())
            .Returns(x => "hash-" + x.Arg<string>());
        _passwords.Hash(Arg.Any<string>()).Returns("password-hash");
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
    }

    private AppInvitations Links() => new(_linkReads, _linkWrites);

    private CreateAppAdminHandler Handler() => new(
        _reads,
        _writes,
        _users,
        _roles,
        _passwords,
        _verification,
        _sender,
        Links(),
        Microsoft.Extensions.Options.Options.Create(new AuthSettings()),
        TimeProvider.System,
        _unitOfWork);

    [Fact]
    public async Task Handle_RolesSeeded_CreatesInvitedAdminWithTheRole()
    {
        var roleId = Guid.CreateVersion7();
        _roles
            .FindIdByCodeAsync(_appId, StaticRoleCodes.SystemAdmin, Arg.Any<CancellationToken>())
            .Returns(roleId);

        var id = await Handler().Handle(
            new CreateAppAdminCommand(_appId, "Admin@Mail.com", "Admin"));

        await _writes.Received(1).AddAsync(
            Arg.Is<Account>(x => x!.Id == id
                && x.Status == AccountStatus.Invited
                && x.Email.Value == "admin@mail.com"),
            Arg.Any<CancellationToken>());
        await _sender.Received(1).SendAsync(
            Arg.Is<InvitationMessage>(x => x!.Email == "admin@mail.com" && x.Token == "123456"),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_RolesNotSeeded_ThrowsAndCreatesNothing()
    {
        _roles
            .FindIdByCodeAsync(_appId, StaticRoleCodes.SystemAdmin, Arg.Any<CancellationToken>())
            .Returns((Guid?)null);

        await Should.ThrowAsync<BadRequestException>(() => Handler()
            .Handle(new CreateAppAdminCommand(_appId, "admin@mail.com", "Admin")));

        await _writes.DidNotReceive().AddAsync(Arg.Any<Account>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_EmailAlreadyUsed_ThrowsConflict()
    {
        _roles
            .FindIdByCodeAsync(_appId, StaticRoleCodes.SystemAdmin, Arg.Any<CancellationToken>())
            .Returns(Guid.CreateVersion7());
        _reads
            .ExistsAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(true);

        await Should.ThrowAsync<ConflictException>(() => Handler()
            .Handle(new CreateAppAdminCommand(_appId, "admin@mail.com", "Admin")));
    }

    [Fact]
    public async Task Handle_AdminStillInvited_SendsANewCode()
    {
        var roleId = Guid.CreateVersion7();
        var account = Account.Create(
            Guid.CreateVersion7(),
            "admin@mail.com",
            Email.Create("admin@mail.com"),
            "password-hash",
            AccountStatus.Invited);
        _roles
            .FindIdByCodeAsync(_appId, StaticRoleCodes.SystemAdmin, Arg.Any<CancellationToken>())
            .Returns(roleId);
        _reads
            .ExistsAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(true);
        _reads
            .FindByLoginAsync("admin@mail.com", Arg.Any<CancellationToken>())
            .Returns(account);
        _reads
            .GetRolesAsync(account.Id, Arg.Any<CancellationToken>())
            .Returns([new RoleRefDto(roleId, StaticRoleCodes.SystemAdmin, "System administrator")]);

        var id = await Handler().Handle(
            new CreateAppAdminCommand(_appId, "admin@mail.com", "Admin"));

        id.ShouldBe(account.Id);
        await _sender.Received(1).SendAsync(
            Arg.Is<InvitationMessage>(x => x!.Email == "admin@mail.com" && x.Token == "123456"),
            Arg.Any<CancellationToken>());
        await _writes.DidNotReceive().AddAsync(Arg.Any<Account>(), Arg.Any<CancellationToken>());
    }
}
