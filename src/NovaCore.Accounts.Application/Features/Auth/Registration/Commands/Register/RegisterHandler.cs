using Microsoft.Extensions.Options;

using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Roles;
using NovaCore.Accounts.Application.Abstractions.Persistence.Users;
using NovaCore.Accounts.Application.Abstractions.Security;
using NovaCore.Accounts.Application.Abstractions.Settings;
using NovaCore.Accounts.Application.Abstractions.Verification;
using NovaCore.Accounts.Domain.Auth.Accounts;
using NovaCore.Accounts.Domain.Auth.Enums;
using NovaCore.Accounts.Domain.Users;
using NovaCore.Accounts.Domain.Users.Enums;
using NovaCore.Accounts.Domain.Users.ValueObjects;
using NovaCore.BuildingBlock.Application.Abstractions.Security;
using NovaCore.BuildingBlock.Domain.ValueObjects;

using ValidationException = NovaCore.BuildingBlock.Application.Exceptions.ValidationException;

namespace NovaCore.Accounts.Application.Features.Auth.Registration.Commands.Register;

public sealed class RegisterHandler(
    IAccountReadService accountReadService,
    IAccountWriteService accountWriteService,
    IUserWriteService userWriteService,
    IRoleReadService roleReadService,
    IPasswordService passwordService,
    IAccountAppWriteService accountAppWriteService,
    IClientSettingsReader clientSettingsReader,
    IEmailVerificationService emailVerificationService,
    IOptions<AuthSettings> options,
    TimeProvider timeProvider,
    IUnitOfWork unitOfWork) : ICommandHandler<RegisterCommand, Guid>
{
    private readonly AuthSettings _settings = options.Value;

    public async Task<Guid> Handle(
        RegisterCommand request,
        CancellationToken ct = default)
    {
        var settings = await clientSettingsReader.GetAsync(
            request.ClientKey,
            ct);
        EnsureRequiredFields(request, settings);

        var username = Account.NormalizeUsername(request.Username);

        var exists = await accountReadService.ExistsAsync(
            username,
            request.Email,
            ct);
        if (exists)
            throw new ConflictException("Username or email is already registered.");

        var roleIds = await FindRoleIdsAsync(settings, ct);
        if (roleIds.Length == 0)
            throw new ConflictException("No default role is configured; registration is unavailable.");

        var id = Guid.CreateVersion7();
        var name = HasName(request)
            ? PersonalName.Create(
                request.FirstName!,
                request.MiddleName,
                request.LastName!)
            : null;
        var status = settings.RequiresApproval
            ? AccountStatus.PendingApproval
            : AccountStatus.Active;

        var account = Account.Create(
            id,
            username,
            Email.Create(request.Email.Trim()),
            passwordService.Hash(request.Password),
            status,
            settings.ClientId);

        foreach (var roleId in roleIds)
            account.AssignRole(roleId);

        var now = timeProvider.GetUtcNow().UtcDateTime;
        var code = emailVerificationService.NewCode();

        account.IssueEmailVerification(
            emailVerificationService.HashCode(code),
            now.Add(_settings.EmailVerificationLifetime));

        var user = User.Create(
            id,
            username,
            ResolveDisplayName(
                request,
                name,
                username),
            UserType.Customer,
            UserStatus.Active);

        if (name is not null)
            user.UpdateProfile(name);

        if (!string.IsNullOrWhiteSpace(request.PhoneNumber))
            user.SetPrimaryValue(ContactType.Phone, request.PhoneNumber.Trim());

        await unitOfWork.ExecuteTransactionAsync(
            async () =>
            {
                await accountWriteService.AddAsync(account, ct);
                await userWriteService.AddAsync(user, ct);

                if (settings.AppId is not null)
                {
                    var link = AccountApp.CreateActive(
                        id,
                        settings.AppId.Value,
                        settings.ClientId);
                    await accountAppWriteService.AddAsync(link, ct);
                }

                await unitOfWork.SaveChangesAsync(ct);
            },
            ct: ct);

        await emailVerificationService.SendAsync(
            account.Email.Value,
            code,
            ct);

        return id;
    }

    /// <summary>
    /// Roles of the app the user registers through; the global default roles while the app has none
    /// </summary>
    /// <param name="settings">Settings of the calling client</param>
    /// <returns>A collection of role ids</returns>
    private async Task<Guid[]> FindRoleIdsAsync(
        ClientSettings settings,
        CancellationToken ct)
    {
        var appRoles = settings.AppId is { } appId
            ? await roleReadService.FindAppDefaultIdsAsync(appId, ct)
            : [];
        if (appRoles.Length > 0) return appRoles;

        return await roleReadService.FindDefaultIdsAsync(ct);
    }

    private static void EnsureRequiredFields(
        RegisterCommand request,
        ClientSettings settings)
    {
        var fields = settings.Registration?.Fields;
        if (ClientSettings.IsRequiredAtRegistration(fields?.DisplayName) && string.IsNullOrWhiteSpace(request.DisplayName))
            throw new ValidationException(nameof(request.DisplayName), "Display name is required.");

        if (ClientSettings.IsRequiredAtRegistration(fields?.Phone) && string.IsNullOrWhiteSpace(request.PhoneNumber))
            throw new ValidationException(nameof(request.PhoneNumber), "Phone number is required.");
    }

    private static bool HasName(RegisterCommand request)
        => !string.IsNullOrWhiteSpace(request.FirstName) && !string.IsNullOrWhiteSpace(request.LastName);

    private static string ResolveDisplayName(
        RegisterCommand request,
        PersonalName? name,
        string username)
        => !string.IsNullOrWhiteSpace(request.DisplayName)
            ? request.DisplayName.Trim()
            : name?.FullName ?? username;
}
