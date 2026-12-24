using NovaCore.BuildingBlock.Persistence.Ef.DbContext;

namespace NovaCore.Accounts.Persistence.Engine;

public sealed class AccountsDbContext(
    DbContextOptions<AccountsDbContext> options)
    : DbContextBase(options)
{
    public DbSet<Account> Accounts { get; set; } = null!;
    public DbSet<AccountApp> AccountApps { get; set; } = null!;
    public DbSet<Device> Devices { get; set; } = null!;
    public DbSet<Session> Sessions { get; set; } = null!;
    public DbSet<RefreshToken> RefreshTokens { get; set; } = null!;
    public DbSet<LoginHistory> LoginHistories { get; set; } = null!;
    public DbSet<Role> Roles { get; set; } = null!;
    public DbSet<AppRegistrationRole> AppRegistrationRoles { get; set; } = null!;
    public DbSet<PermissionGroup> PermissionGroups { get; set; } = null!;
    public DbSet<PermissionDefinition> PermissionDefinitions { get; set; } = null!;
    public DbSet<PermissionGrant> PermissionGrants { get; set; } = null!;
    public DbSet<User> Users { get; set; } = null!;
}
