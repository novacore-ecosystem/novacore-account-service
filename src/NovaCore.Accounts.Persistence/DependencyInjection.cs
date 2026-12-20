using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using NovaCore.BuildingBlock.Application.Abstractions.Persistence;
using NovaCore.BuildingBlock.Application.Extensions;
using NovaCore.BuildingBlock.Persistence.Audit;
using NovaCore.BuildingBlock.MultiTenancy.Ef;
using NovaCore.BuildingBlock.MultiTenancy.Ef.Configuration;
using NovaCore.BuildingBlock.Persistence.Ef.PostgreSql;
using NovaCore.Accounts.Persistence.Engine.UnitOfWork;

using Npgsql;

using OpenTelemetry.Trace;

namespace NovaCore.Accounts.Persistence;

public static class DependencyInjection
{
    /// <summary>
    /// Registers database access
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    public static IServiceCollection AddPersistence(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddDatabaseContext(configuration)
            .AddRepositories()
            .AddPersistenceServices()
            .AddUnitOfWork()
            .AddAuditHierarchy();

        return services;
    }

    /// <summary>
    /// Traces database calls
    /// </summary>
    /// <param name="builder">Tracer builder</param>
    /// <returns>The same builder</returns>
    public static TracerProviderBuilder AddPersistenceTracing(
        this TracerProviderBuilder builder)
    {
        return builder.AddNpgsql();
    }

    /// <summary>
    /// Registers the context that follows the current tenant
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddDatabaseContext(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection is not configured.");
        var options = new TenantDbOptions
        {
            HostConnectionString = connectionString,
        };

        services.AddTenantDbContext<AccountsDbContext>(options);

        return services;
    }

    /// <summary>
    /// Registers repositories
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddRepositories(
        this IServiceCollection services)
    {
        return services.AddScopedByInterface(
            typeof(IRepository<>),
            typeof(AccountsDbContext));
    }

    /// <summary>
    /// Registers read and write services
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddPersistenceServices(
        this IServiceCollection services)
    {
        return services.AddScopedByInterface(
            typeof(IPersistenceService),
            typeof(AccountsDbContext));
    }

    /// <summary>
    /// Registers the unit of work
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddUnitOfWork(
        this IServiceCollection services)
    {
        return services.AddScoped<IUnitOfWork, AccountsUnitOfWork>();
    }

    /// <summary>
    /// Declares how audit entries group their entities
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddAuditHierarchy(
        this IServiceCollection services)
    {
        services.ConfigureAuditHierarchy(builder =>
        {
            // ==================== Auth ====================
            // Entities of the Auth module. Add new Auth entities here so the module can be split out later

            builder.Entity<Account>().IsRoot(x => x.Id);
            builder
                .Entity<AccountRole>()
                .BelongsTo<Account>(x => x.AccountId);
            builder
                .Entity<AccountApp>()
                .BelongsTo<Account>(x => x.AccountId);
            builder
                .Entity<PasswordHistory>()
                .BelongsTo<Account>(x => x.AccountId);

            builder.Entity<Device>().IsRoot(x => x.Id);

            builder.Entity<Session>().IsRoot(x => x.Id);

            builder.Entity<RefreshToken>().IsRoot(x => x.Id);

            builder.Entity<LoginHistory>().IsRoot(x => x.Id);

            builder.Entity<Role>().IsRoot(x => x.Id);
            builder
                .Entity<RoleTranslation>()
                .BelongsTo<Role>(x => x.Id);

            builder.Entity<PermissionGroup>().IsRoot(x => x.Id);

            builder.Entity<PermissionDefinition>().IsRoot(x => x.Id);

            builder.Entity<PermissionGrant>().IsRoot(x => x.Id);

            // ==================== Users ====================
            // Entities of the Users module. Add new Users entities here so the module can be split out later

            builder.Entity<User>().IsRoot(x => x.Id);
            builder
                .Entity<UserProfile>()
                .BelongsTo<User>(x => x.UserId);
            builder
                .Entity<UserAvatar>()
                .BelongsTo<User>(x => x.UserId);
            builder
                .Entity<UserContact>()
                .BelongsTo<User>(x => x.UserId);
            builder
                .Entity<UserAddress>()
                .BelongsTo<User>(x => x.UserId);
            builder
                .Entity<UserSetting>()
                .BelongsTo<User>(x => x.UserId);
            builder
                .Entity<UserNotificationSetting>()
                .BelongsTo<User>(x => x.UserId);
            builder
                .Entity<UserPrivacySetting>()
                .BelongsTo<User>(x => x.UserId);
            builder
                .Entity<UserVerification>()
                .BelongsTo<User>(x => x.UserId);
        });

        return services;
    }
}
