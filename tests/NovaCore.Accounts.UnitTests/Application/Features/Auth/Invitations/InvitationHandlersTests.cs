using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Roles;
using NovaCore.Accounts.Application.Abstractions.Persistence.Users;
using NovaCore.Accounts.Application.Abstractions.Settings;
using NovaCore.Accounts.Application.Abstractions.Verification;
using NovaCore.Accounts.Application.Features.Auth.Invitations;
using NovaCore.Accounts.Application.Features.Auth.Invitations.Commands.AcceptInvitation;
using NovaCore.Accounts.Application.Features.Auth.Invitations.Commands.InviteMember;
using NovaCore.Accounts.Application.Features.Auth.Invitations.Commands.ResendInvitation;
using NovaCore.Accounts.Application.Features.Auth.Roles.DTOs;
using NovaCore.BuildingBlock.Application.Abstractions.Security;

using ValidationException = NovaCore.BuildingBlock.Application.Exceptions.ValidationException;

namespace NovaCore.Accounts.UnitTests.Application.Features.Auth.Invitations;

public sealed class InvitationHandlersTests
{
    private readonly IAccountReadService _reads = Substitute.For<IAccountReadService>();
    private readonly IAccountWriteService _writes = Substitute.For<IAccountWriteService>();
    private readonly IUserWriteService _users = Substitute.For<IUserWriteService>();
    private readonly IRoleReadService _roles = Substitute.For<IRoleReadService>();
    private readonly IPrivilegeGuard _privileges = Substitute.For<IPrivilegeGuard>();
    private readonly IPasswordService _passwords = Substitute.For<IPasswordService>();
    private readonly IEmailVerificationService _verification = Substitute.For<IEmailVerificationService>();
    private readonly IInvitationSender _sender = Substitute.For<IInvitationSender>();
    private readonly IAccountAppReadService _linkReads = Substitute.For<IAccountAppReadService>();
    private readonly IAccountAppWriteService _linkWrites = Substitute.For<IAccountAppWriteService>();
    private readonly IAuthAttemptGuard _guard = Substitute.For<IAuthAttemptGuard>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();

    public InvitationHandlersTests()
    {
        _sender.NewToken().Returns("123456");
        _linkReads
            .ListPendingAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
            .Returns([]);
        _verification
            .HashCode(Arg.Any<string>())
            .Returns(x => "hash-" + x.Arg<string>());
        _passwords.Hash(Arg.Any<string>()).Returns("password-hash");
        _roles
            .GetAppIdsAsync(Arg.Any<IReadOnlyCollection<Guid>>(), Arg.Any<CancellationToken>())
            .Returns([]);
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

    private InviteMemberHandler InviteHandler() => new(
        _reads,
        _writes,
        _users,
        _roles,
        _privileges,
        _passwords,
        _verification,
        _sender,
        Links(),
        Substitute.For<ICurrentApp>(),
        Microsoft.Extensions.Options.Options.Create(new AuthSettings()),
        TimeProvider.System,
        _unitOfWork);

    [Fact]
    public async Task Invite_NewEmail_CreatesInvitedAccountAndSendsTheCode()
    {
        var roleId = Guid.CreateVersion7();
        _roles
            .GetDetailAsync(roleId, Arg.Any<CancellationToken>())
            .Returns(new RoleDetailDto(roleId, "editor", "Editor", null, false, false, ["a:b:view"], []));

        var id = await InviteHandler().Handle(
            new InviteMemberCommand("Mina@Mail.com", "Mina", [roleId]));

        await _writes.Received(1).AddAsync(
            Arg.Is<Account>(x => x!.Id == id
                && x.Status == AccountStatus.Invited
                && x.Email.Value == "mina@mail.com"
                && x.EmailVerificationCodeHash == "hash-123456"),
            Arg.Any<CancellationToken>());
        await _privileges.Received(1).EnsureCanGrantAsync(
            Arg.Is<IReadOnlyCollection<string>>(x => x!.Contains("a:b:view")),
            Arg.Any<CancellationToken>());
        await _sender.Received(1).SendAsync(
            Arg.Is<InvitationMessage>(x => x!.Email == "mina@mail.com" && x.Token == "123456"),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Invite_EmailAlreadyUsed_ThrowsConflict()
    {
        _reads
            .ExistsAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(true);

        await Should.ThrowAsync<ConflictException>(() => InviteHandler()
            .Handle(new InviteMemberCommand("mina@mail.com", "Mina", [])));

        await _writes.DidNotReceive().AddAsync(Arg.Any<Account>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Invite_RolesBeyondTheCaller_WritesNothing()
    {
        var roleId = Guid.CreateVersion7();
        _roles
            .GetDetailAsync(roleId, Arg.Any<CancellationToken>())
            .Returns(new RoleDetailDto(roleId, "admin", "Admin", null, false, false, ["x:y:manage"], []));
        _privileges
            .EnsureCanGrantAsync(Arg.Any<IReadOnlyCollection<string>>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromException(new ForbiddenException("no")));

        await Should.ThrowAsync<ForbiddenException>(() => InviteHandler()
            .Handle(new InviteMemberCommand("mina@mail.com", "Mina", [roleId])));

        await _writes.DidNotReceive().AddAsync(Arg.Any<Account>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Resend_InvitedAccount_StoresAndSendsANewCode()
    {
        var account = Account.Create(
            Guid.CreateVersion7(),
            "mina@mail.com",
            Email.Create("mina@mail.com"),
            "hash",
            AccountStatus.Invited);
        _reads.FindByIdAsync(account.Id, Arg.Any<CancellationToken>()).Returns(account);
        var handler = new ResendInvitationHandler(
            _reads,
            _writes,
            _verification,
            _sender,
            Links(),
            Microsoft.Extensions.Options.Options.Create(new AuthSettings()),
            TimeProvider.System);

        await handler.Handle(new ResendInvitationCommand(account.Id));

        await _writes.Received(1).IssueEmailVerificationAsync(
            account.Id,
            "hash-123456",
            Arg.Any<DateTime>(),
            Arg.Any<CancellationToken>());
        await _sender.Received(1).SendAsync(
            Arg.Is<InvitationMessage>(x => x!.Email == "mina@mail.com" && x.Token == "123456"),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Resend_ActiveAccount_ThrowsConflict()
    {
        var account = Account.Create(
            Guid.CreateVersion7(),
            "mina@mail.com",
            Email.Create("mina@mail.com"),
            "hash");
        _reads.FindByIdAsync(account.Id, Arg.Any<CancellationToken>()).Returns(account);
        var handler = new ResendInvitationHandler(
            _reads,
            _writes,
            _verification,
            _sender,
            Links(),
            Microsoft.Extensions.Options.Options.Create(new AuthSettings()),
            TimeProvider.System);

        await Should.ThrowAsync<ConflictException>(() => handler.Handle(new ResendInvitationCommand(account.Id)));
    }

    private AcceptInvitationHandler AcceptHandler() => new(
        _reads,
        _writes,
        _verification,
        _passwords,
        _guard,
        Links(),
        TimeProvider.System);

    [Fact]
    public async Task Accept_RightCode_SetsThePasswordAndResetsTheGuard()
    {
        var account = Account.Create(
            Guid.CreateVersion7(),
            "mina@mail.com",
            Email.Create("mina@mail.com"),
            "hash",
            AccountStatus.Invited);
        _reads.FindByLoginAsync("mina@mail.com", Arg.Any<CancellationToken>()).Returns(account);
        _writes
            .AcceptInvitationAsync(
                account.Id,
                "hash-123456",
                "password-hash",
                Arg.Any<DateTime>(),
                Arg.Any<CancellationToken>())
            .Returns(true);

        await AcceptHandler().Handle(new AcceptInvitationCommand("mina@mail.com", "123456", "Secret123"));

        await _guard.Received(1).ResetCodeAsync(
            AuthCodePurpose.Invitation,
            "mina@mail.com",
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Accept_WrongCode_ThrowsValidationAndCountsTheFailure()
    {
        await Should.ThrowAsync<ValidationException>(() => AcceptHandler()
            .Handle(new AcceptInvitationCommand("mina@mail.com", "000000", "Secret123")));

        await _guard.Received(1).RegisterCodeFailureAsync(
            AuthCodePurpose.Invitation,
            "mina@mail.com",
            Arg.Any<CancellationToken>());
    }
}
