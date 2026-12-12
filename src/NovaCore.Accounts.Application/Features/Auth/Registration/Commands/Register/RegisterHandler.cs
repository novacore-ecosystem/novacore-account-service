using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Roles;
using NovaCore.Accounts.Application.Abstractions.Persistence.Users;
using NovaCore.Accounts.Domain.Auth.Accounts;
using NovaCore.Accounts.Domain.Auth.Enums;
using NovaCore.Accounts.Domain.Users;
using NovaCore.Accounts.Domain.Users.Enums;
using NovaCore.Accounts.Domain.Users.ValueObjects;
using NovaCore.BuildingBlock.Application.Abstractions.Security;
using NovaCore.BuildingBlock.Domain.ValueObjects;

namespace NovaCore.Accounts.Application.Features.Auth.Registration.Commands.Register;

public sealed class RegisterHandler(
    IAccountReadService accountReadService,
    IAccountWriteService accountWriteService,
    IUserWriteService userWriteService,
    IRoleReadService roleReadService,
    IPasswordService passwordService,
    IUnitOfWork unitOfWork) : ICommandHandler<RegisterCommand, Guid>
{
    public async Task<Guid> Handle(
        RegisterCommand request,
        CancellationToken ct = default)
    {
        var username = Account.NormalizeUsername(request.Username);

        if (await accountReadService.ExistsAsync(username, request.Email, ct))
            throw new ConflictException("Username or email is already registered.");

        var roleIds = await roleReadService.FindDefaultIdsAsync(ct);

        if (roleIds.Length == 0)
            throw new ConflictException("No default role is configured; registration is unavailable.");

        var id = Guid.CreateVersion7();
        var name = HasName(request)
            ? PersonalName.Create(request.FirstName!, request.MiddleName, request.LastName!)
            : null;

        var account = Account.Create(
            id,
            username,
            Email.Create(request.Email.Trim()),
            passwordService.Hash(request.Password),
            AccountStatus.Active);
        foreach (var roleId in roleIds)
            account.AssignRole(roleId);

        var user = User.Create(
            id,
            username,
            ResolveDisplayName(request, name, username),
            UserType.Customer,
            UserStatus.Active);

        if (name is not null)
            user.UpdateProfile(name);

        if (!string.IsNullOrWhiteSpace(request.PhoneNumber))
            user.SetPrimaryValue(ContactType.Phone, request.PhoneNumber.Trim());

        await unitOfWork.ExecuteTransactionAsync(async () =>
        {
            await accountWriteService.AddAsync(account, ct);
            await userWriteService.AddAsync(user, ct);
            await unitOfWork.SaveChangesAsync(ct);
        }, ct: ct);

        return id;
    }

    private static bool HasName(RegisterCommand request)
        => !string.IsNullOrWhiteSpace(request.FirstName) && !string.IsNullOrWhiteSpace(request.LastName);

    private static string ResolveDisplayName(
        RegisterCommand request,
        PersonalName? name,
        string username)
        => !string.IsNullOrWhiteSpace(request.DisplayName) ? request.DisplayName.Trim() : name?.FullName ?? username;
}
