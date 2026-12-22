using Microsoft.EntityFrameworkCore;

using NovaCore.Accounts.Domain.Auth.Accounts;
using NovaCore.Accounts.Domain.Auth.Permissions;
using NovaCore.Accounts.Domain.Auth.ValueObjects;
using NovaCore.Accounts.Domain.Users;
using NovaCore.Accounts.Domain.Users.Enums;
using NovaCore.BuildingBlock.Application.Abstractions.Security;
using NovaCore.BuildingBlock.Domain.ValueObjects;
using NovaCore.BuildingBlock.Migration;
using NovaCore.BuildingBlock.Migration.Processors;
using NovaCore.BuildingBlock.SharedKernel.Authorization;
using NovaCore.BuildingBlock.SharedKernel.Constants;
using NovaCore.Accounts.DbMigrator.Seeders.Accounts.Processors.SeedRootAccount.Models;

namespace NovaCore.Accounts.DbMigrator.Seeders.Accounts.Processors.SeedRootAccount;

/// <summary>
/// Creates the first account with its user and the root permission; an existing one is left untouched
/// </summary>
public sealed class SeedRootAccountProcessor(
    AccountsDbContext dbContext,
    IPasswordService passwordService,
    ILogger<SeedRootAccountProcessor> logger) : ProcessorBase<ProcessorOptions>
{
    private const string _seedKey = "root-account";

    public override string Name => AccountSeederKeys.SeedRootAccount;

    protected override async Task ProcessAsync(CancellationToken ct)
    {
        var seed = await ReadSeedAsync(ct);

        if (string.IsNullOrWhiteSpace(seed.Username)
            || string.IsNullOrWhiteSpace(seed.Email)
            || string.IsNullOrWhiteSpace(seed.Password))
            throw new InvalidOperationException("The root account needs Username, Email and Password in root-account.secret.seed.json.");

        var username = Account.NormalizeUsername(seed.Username);
        var rootKey = PermissionKey.Create(Permissions.Root);
        var rootPermission = await dbContext.PermissionDefinitions.FirstOrDefaultAsync(
            x => x.Key == rootKey,
            ct)
            ?? throw new InvalidOperationException("Root permission is missing; seed the permission catalog first.");

        var existing = await dbContext.Accounts.FirstOrDefaultAsync(
            x => x.Username == username,
            ct);
        if (existing is not null)
        {
            await EnsureRootGrantAsync(existing.Id, rootPermission, ct);
            return;
        }

        var id = Guid.TryParse(
            seed.Id,
            out var fixedId) && fixedId != Guid.Empty
            ? fixedId
            : Guid.CreateVersion7();
        var account = Account.Create(
            id,
            username,
            Email.Create(seed.Email.Trim()),
            passwordService.Hash(seed.Password));
        account.ConfirmEmail();

        dbContext.Accounts.Add(account);
        dbContext.PermissionGrants.Add(PermissionGrant.Create(
            rootPermission,
            PermissionProviderName.User,
            id.ToString()));
        dbContext.Users.Add(User.Create(
            id,
            username,
            username,
            UserType.Administrator,
            UserStatus.Active));

        await dbContext.SaveChangesAsync(ct);
    }

    private async Task EnsureRootGrantAsync(
        Guid accountId,
        PermissionDefinition rootPermission,
        CancellationToken ct)
    {
        var accountKey = accountId.ToString();
        var hasGrant = await dbContext.PermissionGrants.AnyAsync(
            x => x.PermissionDefinitionId == rootPermission.Id
                && x.ProviderName == PermissionProviderName.User
                && x.ProviderKey == accountKey,
            ct);
        if (hasGrant)
        {
            logger.LogInformation("Root account already exists");
            return;
        }

        dbContext.PermissionGrants.Add(PermissionGrant.Create(
            rootPermission,
            PermissionProviderName.User,
            accountKey));
        await dbContext.SaveChangesAsync(ct);
        logger.LogInformation("Root account grant restored");
    }

    private static async Task<RootAccountSeed> ReadSeedAsync(
        CancellationToken ct)
    {
        var files = SeedFiles.Resolve(
            Path.Combine(
                SeedFiles.DirectoryOf(typeof(SeedRootAccountProcessor)),
                "Seeds"));
        var file = files.FirstOrDefault(x => x.Key == _seedKey)
            ?? throw new InvalidOperationException($"Seed file {_seedKey}{SeedFiles.Suffix} is missing next to the processor.");

        return await SeedFiles.ReadAsync<RootAccountSeed>(file, ct);
    }
}