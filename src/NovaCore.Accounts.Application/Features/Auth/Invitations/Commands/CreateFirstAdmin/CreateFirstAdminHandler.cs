using Microsoft.Extensions.Options;

using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Roles;
using NovaCore.Accounts.Application.Abstractions.Persistence.Users;
using NovaCore.Accounts.Application.Abstractions.Security;
using NovaCore.Accounts.Application.Abstractions.Verification;
using NovaCore.Accounts.Domain.Auth.Accounts;
using NovaCore.Accounts.Domain.Auth.Constants;
using NovaCore.Accounts.Domain.Auth.Enums;
using NovaCore.Accounts.Domain.Users;
using NovaCore.Accounts.Domain.Users.Enums;
using NovaCore.BuildingBlock.Application.Abstractions.Security;
using NovaCore.BuildingBlock.Domain.ValueObjects;

namespace NovaCore.Accounts.Application.Features.Auth.Invitations.Commands.CreateFirstAdmin;

public sealed class CreateFirstAdminHandler(
    IAccountReadService accountReadService,
    IAccountWriteService accountWriteService,
    IUserWriteService userWriteService,
    IRoleReadService roleReadService,
    IPasswordService passwordService,
    IEmailVerificationService emailVerificationService,
    IOptions<AuthSettings> options,
    TimeProvider timeProvider,
    IUnitOfWork unitOfWork) : ICommandHandler<CreateFirstAdminCommand, Guid>
{
    private readonly AuthSettings _settings = options.Value;

    public async Task<Guid> Handle(
        CreateFirstAdminCommand request,
        CancellationToken ct = default)
    {
        // Roles of the app must be seeded first
        var roleId = await roleReadService.FindIdByCodeAsync(
            request.AppId,
            StaticRoleCodes.SystemAdmin,
            ct)
            ?? throw new BadRequestException("The roles of this app are not seeded yet.");

        var email = Email.Create(request.Email.Trim().ToLowerInvariant());
        var username = Account.NormalizeUsername(email.Value);

        var exists = await accountReadService.ExistsAsync(
            username,
            email.Value,
            ct);
        if (exists)
            throw new ConflictException("This email already has an account.");

        var id = Guid.CreateVersion7();
        var now = timeProvider.GetUtcNow().UtcDateTime;
        var code = emailVerificationService.NewCode();

        // The admin sets the real password when accepting the invitation
        var placeholderPassword = passwordService.Hash($"{Guid.NewGuid():N}{Guid.NewGuid():N}");
        var account = Account.Create(
            id,
            username,
            email,
            placeholderPassword,
            AccountStatus.Invited);
        account.IssueEmailVerification(
            emailVerificationService.HashCode(code),
            now.Add(_settings.InvitationLifetime));
        account.AssignRole(roleId);

        var displayName = string.IsNullOrWhiteSpace(request.Name)
            ? username.Split('@')[0]
            : request.Name.Trim();
        var user = User.Create(
            id,
            username,
            displayName,
            UserType.Employee,
            UserStatus.PendingVerification);

        await unitOfWork.ExecuteTransactionAsync(
            async () =>
            {
                await accountWriteService.AddAsync(account, ct);
                await userWriteService.AddAsync(user, ct);
                await unitOfWork.SaveChangesAsync(ct);
            },
            ct: ct);

        await emailVerificationService.SendAsync(
            email.Value,
            code,
            ct);

        return id;
    }
}
