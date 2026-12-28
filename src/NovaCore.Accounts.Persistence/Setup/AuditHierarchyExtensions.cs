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
using static NovaCore.Accounts.Persistence.DependencyInjection;

namespace NovaCore.Accounts.Persistence.Setup;

internal static class AuditHierarchyExtensions
{
    /// <summary>
    /// Declares how audit entries group their entities
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <returns>The same collection</returns>
    internal static IServiceCollection AddAuditHierarchy(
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
