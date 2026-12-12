using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

using NovaCore.Accounts.Application.Common;
using NovaCore.Accounts.Domain.Auth.Roles;
using NovaCore.Accounts.Domain.Auth.ValueObjects;
using NovaCore.Accounts.Persistence.Engine;
using NovaCore.BuildingBlock.Migration.Processors;

namespace NovaCore.Accounts.DbMigrator.Seeders.Roles.Processors.SeedSystemRoles;

/// <summary>
/// Creates the roles the platform relies on; existing ones are left untouched.
/// </summary>
public sealed class SeedSystemRolesProcessor(
    AccountsDbContext dbContext,
    ILogger<SeedSystemRolesProcessor> logger) : ProcessorBase<ProcessorOptions>
{
    private static readonly (string Code, string Name, string Description)[] _roles =
    [
        (SystemRoles.Root, "Root", "Unrestricted access to the platform"),
        (SystemRoles.Admin, "Administrator", "Manages accounts, users and roles"),
        (SystemRoles.User, "User", "Default role of registered accounts"),
    ];

    public override string Name => RoleSeederKeys.SeedSystemRoles;

    protected override async Task ProcessAsync(CancellationToken ct)
    {
        var existing = (await dbContext.Roles.Select(x => x.Code).ToListAsync(ct))
            .Select(x => x.Value)
            .ToHashSet();

        foreach (var (code, name, description) in _roles.Where(x => !existing.Contains(x.Code)))
        {
            dbContext.Roles.Add(Role.Create(
                name,
                RoleCode.Create(code),
                description,
                isSystemRole: true));
            logger.LogInformation("Seeded role {Code}", code);
        }

        await dbContext.SaveChangesAsync(ct);
    }
}
