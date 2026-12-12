using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

using NovaCore.Accounts.Application.Common;
using NovaCore.Accounts.Domain.Auth.Accounts;
using NovaCore.Accounts.Domain.Auth.ValueObjects;
using NovaCore.Accounts.Domain.Users;
using NovaCore.Accounts.Domain.Users.Enums;
using NovaCore.Accounts.Persistence.Engine;
using NovaCore.BuildingBlock.Application.Abstractions.Security;
using NovaCore.BuildingBlock.Domain.ValueObjects;
using NovaCore.BuildingBlock.Migration.Processors;

namespace NovaCore.Accounts.DbMigrator.Seeders.Accounts.Processors.SeedRootAccount;

/// <summary>
/// Creates the first account with its user and the root role; an existing one is left untouched.
/// </summary>
public sealed class SeedRootAccountProcessor(
    AccountsDbContext dbContext,
    IPasswordService passwordService,
    ILogger<SeedRootAccountProcessor> logger) : ProcessorBase<SeedRootAccountOptions>
{
    public override string Name => AccountSeederKeys.SeedRootAccount;

    protected override async Task ProcessAsync(CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(Options.Username)
            || string.IsNullOrWhiteSpace(Options.Email)
            || string.IsNullOrWhiteSpace(Options.Password))
            throw new InvalidOperationException("The root account needs Username, Email and Password.");

        var username = Account.NormalizeUsername(Options.Username);

        if (await dbContext.Accounts.AnyAsync(x => x.Username == username, ct))
        {
            logger.LogInformation("Root account already exists");
            return;
        }

        var rootCode = RoleCode.Create(SystemRoles.Root);
        var role = await dbContext.Roles.FirstOrDefaultAsync(x => x.Code == rootCode, ct)
            ?? throw new InvalidOperationException("Root role is missing; seed the roles first.");

        var id = Options.Id == Guid.Empty ? Guid.CreateVersion7() : Options.Id;
        var account = Account.Create(
            id,
            username,
            Email.Create(Options.Email.Trim()),
            passwordService.Hash(Options.Password));

        account.ConfirmEmail();
        account.AssignRole(role.Id);

        dbContext.Accounts.Add(account);
        dbContext.Users.Add(User.Create(
            id,
            username,
            username,
            UserType.Administrator,
            UserStatus.Active));

        await dbContext.SaveChangesAsync(ct);
    }
}
