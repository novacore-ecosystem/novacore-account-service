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
using NovaCore.Accounts.Domain.Users;
using NovaCore.Accounts.Domain.Users.Enums;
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
        false);

    [Fact]
    public async Task GetUserById_Missing_ThrowsNotFound()
    {
        var handler = new GetUserByIdHandler(_userReads);

        await Should.ThrowAsync<NotFoundException>(() => handler.Handle(new GetUserByIdQuery(Guid.NewGuid())));
    }

    [Fact]
    public async Task GetCurrentUser_NotSignedIn_ThrowsUnauthorized()
    {
        _currentUser.GetUserId().Returns((Guid?)null);
        var handler = new GetCurrentUserHandler(_currentUser, _snapshots);

        await Should.ThrowAsync<UnauthorizedException>(() => handler.Handle(new GetCurrentUserQuery()));
    }

    [Fact]
    public async Task GetCurrentUser_Valid_ReturnsSnapshotData()
    {
        var id = Guid.CreateVersion7();
        RoleRefDto[] roles = [new(Guid.NewGuid(), "user", "User")];
        _currentUser.GetUserId().Returns(id);
        _snapshots.GetAsync(id, Arg.Any<CancellationToken>()).Returns(new AccountSnapshot(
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
        result.Roles.ShouldBe(roles);
        result.User.Username.ShouldBe("jane");
    }

    [Fact]
    public async Task GetCurrentUser_MissingSnapshot_ThrowsNotFound()
    {
        _currentUser.GetUserId().Returns(Guid.NewGuid());
        var handler = new GetCurrentUserHandler(_currentUser, _snapshots);

        await Should.ThrowAsync<NotFoundException>(() => handler.Handle(new GetCurrentUserQuery()));
    }

    [Fact]
    public async Task UpdateBasicInfo_SetsDisplayNameAndPhone()
    {
        var user = User.Create(
            Guid.CreateVersion7(),
            "jane",
            "jane",
            UserType.Customer);
        _currentUser.GetUserId().Returns(user.Id);
        _userWrites
            .UpdateAsync(user.Id, Arg.Do<Action<User>>(change => change(user)), Arg.Any<CancellationToken>())
            .Returns(Task.CompletedTask);
        var handler = new UpdateBasicInfoHandler(_currentUser, _userWrites, _snapshots);

        await handler.Handle(new UpdateBasicInfoCommand(" Jane Doe ", "+84901234567"));

        user.DisplayName.ShouldBe("Jane Doe");
        user.Contacts.ShouldHaveSingleItem().Value.ShouldBe("+84901234567");
        await _snapshots.Received(1).InvalidateAsync(user.Id, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task UpdateBasicInfo_MissingFields_KeepCurrentValues()
    {
        var user = User.Create(
            Guid.CreateVersion7(),
            "jane",
            "Jane",
            UserType.Customer);
        user.SetPrimaryValue(ContactType.Phone, "+84901234567");
        _currentUser.GetUserId().Returns(user.Id);
        _userWrites
            .UpdateAsync(user.Id, Arg.Do<Action<User>>(change => change(user)), Arg.Any<CancellationToken>())
            .Returns(Task.CompletedTask);
        var handler = new UpdateBasicInfoHandler(_currentUser, _userWrites, _snapshots);

        await handler.Handle(new UpdateBasicInfoCommand(null, null));

        user.DisplayName.ShouldBe("Jane");
        user.Contacts.ShouldHaveSingleItem().Value.ShouldBe("+84901234567");
    }

    [Fact]
    public async Task ChangeUsername_Taken_ThrowsConflict()
    {
        var id = Guid.CreateVersion7();
        _currentUser.GetUserId().Returns(id);
        _accountReads.IsUsernameTakenAsync("john", id, Arg.Any<CancellationToken>()).Returns(true);
        var handler = new ChangeUsernameHandler(_currentUser, _accountReads, _accountWrites, _userWrites, _snapshots, Substitute.For<IUnitOfWork>());

        await Should.ThrowAsync<ConflictException>(() => handler.Handle(new ChangeUsernameCommand(" John ")));
    }

    [Fact]
    public async Task ChangeUsername_Free_UpdatesAccountAndUser()
    {
        var id = Guid.CreateVersion7();
        var unitOfWork = Substitute.For<IUnitOfWork>();
        unitOfWork
            .ExecuteTransactionAsync(Arg.Any<Func<Task>>(), Arg.Any<Func<Task>?>(), Arg.Any<CancellationToken>())
            .Returns(async call =>
            {
                await call.ArgAt<Func<Task>>(0)();
                return true;
            });
        _currentUser.GetUserId().Returns(id);
        var handler = new ChangeUsernameHandler(_currentUser, _accountReads, _accountWrites, _userWrites, _snapshots, unitOfWork);

        await handler.Handle(new ChangeUsernameCommand(" John "));

        await _accountWrites.Received(1).UpdateAsync(id, Arg.Any<Action<Account>>(), Arg.Any<CancellationToken>());
        await _userWrites.Received(1).UpdateAsync(id, Arg.Any<Action<User>>(), Arg.Any<CancellationToken>());
        await _snapshots.Received(1).InvalidateAsync(id, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task UpdateProfile_AppliesNameToUser()
    {
        var user = User.Create(
            Guid.CreateVersion7(),
            "jane",
            "Jane",
            UserType.Customer);
        _currentUser.GetUserId().Returns(user.Id);
        _userWrites
            .UpdateAsync(user.Id, Arg.Do<Action<User>>(change => change(user)), Arg.Any<CancellationToken>())
            .Returns(Task.CompletedTask);
        var handler = new UpdateProfileHandler(_currentUser, _userWrites, _snapshots);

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

        user.DisplayName.ShouldBe("Jane Doe");
        user.Profile!.Occupation.ShouldBe("Engineer");
        user.Profile.Gender.ShouldBe(Gender.Female);
    }

    [Fact]
    public async Task DeleteUser_MarksUserAndAccountDeleted()
    {
        var id = Guid.CreateVersion7();
        var user = User.Create(
            id,
            "jane",
            "Jane",
            UserType.Customer);
        var account = Account.Create(
            id,
            "jane",
            Email.Create("jane@mail.com"),
            "hash");
        var unitOfWork = Substitute.For<IUnitOfWork>();
        unitOfWork
            .ExecuteTransactionAsync(Arg.Any<Func<Task>>(), Arg.Any<Func<Task>?>(), Arg.Any<CancellationToken>())
            .Returns(async call =>
            {
                await call.ArgAt<Func<Task>>(0)();
                return true;
            });
        _userWrites
            .UpdateAsync(id, Arg.Do<Action<User>>(change => change(user)), Arg.Any<CancellationToken>())
            .Returns(Task.CompletedTask);
        _accountWrites
            .UpdateAsync(id, Arg.Do<Action<Account>>(change => change(account)), Arg.Any<CancellationToken>())
            .Returns(Task.CompletedTask);
        var handler = new DeleteUserHandler(_userWrites, _accountWrites, _guard, _snapshots, unitOfWork);

        await handler.Handle(new DeleteUserCommand(id));

        await _guard.Received(1).EnsureCanModifyAccountAsync(id, Arg.Any<CancellationToken>());
        await _snapshots.Received(1).InvalidateAsync(id, Arg.Any<CancellationToken>());
        user.IsDeleted.ShouldBeTrue();
        account.Status.ShouldBe(NovaCore.Accounts.Domain.Auth.Enums.AccountStatus.Deleted);
    }
}
