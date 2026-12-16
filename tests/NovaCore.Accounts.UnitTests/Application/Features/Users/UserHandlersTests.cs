using NovaCore.Accounts.Application.Abstractions.Caching;
using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.Accounts.Application.Abstractions.Persistence.Users;
using NovaCore.Accounts.Application.Abstractions.Security;
using NovaCore.Accounts.Application.Features.Auth.Accounts.DTOs;
using NovaCore.Accounts.Application.Features.Users.Commands.ChangeUsername;
using NovaCore.Accounts.Application.Features.Users.Commands.DeleteUser;
using NovaCore.Accounts.Application.Features.Users.Commands.UpdateBasicInfo;
using NovaCore.Accounts.Application.Features.Users.Commands.UpdateProfile;
using NovaCore.Accounts.Application.Features.Users.DTOs;
using NovaCore.Accounts.Application.Features.Users.Queries.GetCurrentUser;
using NovaCore.Accounts.Application.Features.Users.Queries.GetUserById;
using NovaCore.Accounts.Domain.Auth.Accounts;
using NovaCore.Accounts.Domain.Users.Enums;
using NovaCore.Accounts.Domain.Users.ValueObjects;
using NovaCore.Accounts.Domain.Users;
using NovaCore.BuildingBlock.Application.Abstractions.Persistence;
using NovaCore.BuildingBlock.Application.Abstractions.Services;
using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.BuildingBlock.Domain.ValueObjects;

namespace NovaCore.Accounts.UnitTests.Application.Features.Users;

public sealed class UserHandlersTests
{
    private readonly ICurrentUserService _currentUser = Substitute.For<ICurrentUserService>();
    private readonly IUserReadService _userReads = Substitute.For<IUserReadService>();
    private readonly IUserWriteService _userWrites = Substitute.For<IUserWriteService>();
    private readonly IAccountReadService _accountReads = Substitute.For<IAccountReadService>();
    private readonly IAccountWriteService _accountWrites = Substitute.For<IAccountWriteService>();
    private readonly IAccountSnapshotCache _snapshots = Substitute.For<IAccountSnapshotCache>();
    private readonly IPrivilegeGuard _guard = Substitute.For<IPrivilegeGuard>();

    private static UserDetailDto Detail(Guid id) => new(
        id,
        "jane",
        "Jane Doe",
        UserStatus.Active,
        UserType.Customer,
        "Jane",
        null,
        "Doe",
        null,
        Gender.Unknown,
        null,
        null,
        null,
        null,
        null,
        null,
        null,
        null,
        false,
        null);

    [Fact]
    public async Task GetUserById_Missing_ThrowsNotFound()
    {
        var handler = new GetUserByIdHandler(_userReads);

        await Should.ThrowAsync<NotFoundException>(() => handler.Handle(
            new GetUserByIdQuery(Guid.NewGuid())));
    }

    [Fact]
    public async Task GetCurrentUser_NotSignedIn_ThrowsUnauthorized()
    {
        _currentUser.GetUserId().Returns((Guid?)null);
        var handler = new GetCurrentUserHandler(_currentUser, _snapshots);

        await Should.ThrowAsync<UnauthorizedException>(() => handler.Handle(
            new GetCurrentUserQuery()));
    }

    [Fact]
    public async Task GetCurrentUser_Valid_ReturnsSnapshotData()
    {
        var id = Guid.CreateVersion7();
        RoleRefDto[] roles = [new(
            Guid.NewGuid(),
            "user",
            "User")];
        _currentUser.GetUserId().Returns(id);
        _snapshots
            .GetAsync(id, Arg.Any<CancellationToken>())
            .Returns(new AccountSnapshot(
                id,
                "jane",
                "jane@mail.com",
                true,
                false,
                Detail(id),
                roles,
                ["user:view"]));
        var handler = new GetCurrentUserHandler(_currentUser, _snapshots);

        var result = await handler.Handle(new GetCurrentUserQuery());

        result.Email.ShouldBe("jane@mail.com");
        result.Permissions.ShouldBe(["user:view"]);
        result.Roles.ShouldBe(["user"]);
        result.Username.ShouldBe("jane");
        result.DisplayName.ShouldBe("Jane Doe");
    }

    [Fact]
    public async Task GetCurrentUser_MissingSnapshot_ThrowsNotFound()
    {
        _currentUser.GetUserId().Returns(Guid.NewGuid());
        var handler = new GetCurrentUserHandler(_currentUser, _snapshots);

        await Should.ThrowAsync<NotFoundException>(() => handler.Handle(
            new GetCurrentUserQuery()));
    }

    [Fact]
    public async Task UpdateBasicInfo_PassesFieldsAndInvalidatesSnapshot()
    {
        var id = Guid.CreateVersion7();
        _currentUser.GetUserId().Returns(id);
        var handler = new UpdateBasicInfoHandler(
            _currentUser,
            _userWrites,
            _snapshots);

        await handler.Handle(
            new UpdateBasicInfoCommand(" Jane Doe ", "+84901234567"));

        await _userWrites
            .Received(1)
            .UpdateBasicInfoAsync(
                id,
                " Jane Doe ",
                "+84901234567",
                Arg.Any<CancellationToken>());
        await _snapshots
            .Received(1)
            .InvalidateAsync(id, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ChangeUsername_Taken_ThrowsConflict()
    {
        var id = Guid.CreateVersion7();
        _currentUser.GetUserId().Returns(id);
        _accountReads
            .IsUsernameTakenAsync(
                "john",
                id,
                Arg.Any<CancellationToken>())
            .Returns(true);
        var handler = new ChangeUsernameHandler(
            _currentUser,
            _accountReads,
            _accountWrites,
            _userWrites,
            _snapshots,
            Substitute.For<IUnitOfWork>());

        await Should.ThrowAsync<ConflictException>(() => handler.Handle(
            new ChangeUsernameCommand(" John ")));
    }

    [Fact]
    public async Task ChangeUsername_Free_UpdatesAccountAndUser()
    {
        var id = Guid.CreateVersion7();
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
        _currentUser.GetUserId().Returns(id);
        var handler = new ChangeUsernameHandler(
            _currentUser,
            _accountReads,
            _accountWrites,
            _userWrites,
            _snapshots,
            unitOfWork);

        await handler.Handle(new ChangeUsernameCommand(" John "));

        await _accountWrites
            .Received(1)
            .ChangeUsernameAsync(
                id,
                "john",
                Arg.Any<CancellationToken>());
        await _userWrites
            .Received(1)
            .RenameAsync(
                id,
                "john",
                Arg.Any<CancellationToken>());
        await _snapshots
            .Received(1)
            .InvalidateAsync(id, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task UpdateProfile_PassesFullNameAndDetails()
    {
        var id = Guid.CreateVersion7();
        _currentUser.GetUserId().Returns(id);
        var handler = new UpdateProfileHandler(
            _currentUser,
            _userWrites,
            _snapshots);

        await handler.Handle(new UpdateProfileCommand(
            "Jane",
            null,
            "Doe",
            null,
            Gender.Female,
            null,
            "Engineer",
            null,
            null,
            "en",
            null,
            null));

        await _userWrites.Received(1).UpdateProfileAsync(
            id,
            "Jane Doe",
            Arg.Any<PersonalName>(),
            null,
            Gender.Female,
            string.Empty,
            "Engineer",
            null,
            null,
            Arg.Is<LanguageCode?>(x => x!.Value == "en"),
            null,
            null,
            Arg.Any<CancellationToken>());
        await _snapshots
            .Received(1)
            .InvalidateAsync(id, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DeleteUser_MarksUserAndAccountDeleted()
    {
        var id = Guid.CreateVersion7();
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
        var handler = new DeleteUserHandler(
            _userWrites,
            _accountWrites,
            _guard,
            _snapshots,
            unitOfWork);

        await handler.Handle(new DeleteUserCommand(id));

        await _guard
            .Received(1)
            .EnsureCanModifyAccountAsync(id, Arg.Any<CancellationToken>());
        await _snapshots
            .Received(1)
            .InvalidateAsync(id, Arg.Any<CancellationToken>());
        await _userWrites
            .Received(1)
            .MarkDeletedAsync(id, Arg.Any<CancellationToken>());
        await _accountWrites
            .Received(1)
            .MarkDeletedAsync(id, Arg.Any<CancellationToken>());
    }
}
