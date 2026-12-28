using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using NovaCore.Accounts.Application.Abstractions.Caching;
using NovaCore.Accounts.Application.Abstractions.Security;
using NovaCore.Accounts.Application.Abstractions.Settings;
using NovaCore.Accounts.Application.Abstractions.Verification;
using NovaCore.Accounts.Infrastructure.Caching;
using NovaCore.Accounts.Infrastructure.Messaging;
using NovaCore.Accounts.Infrastructure.Security;
using NovaCore.Accounts.Infrastructure.Security.Jwt;
using NovaCore.Accounts.Infrastructure.Settings;
using NovaCore.Accounts.Infrastructure.Tenancy;
using NovaCore.Accounts.Infrastructure.Verification;
using NovaCore.BuildingBlock.Caching.Redis.DependencyInjection;
using NovaCore.BuildingBlock.Infrastructure.Extensions;
using NovaCore.BuildingBlock.Infrastructure.Security;
using NovaCore.BuildingBlock.MultiTenancy.Grpc.ClientSettings;
using static NovaCore.Accounts.Infrastructure.DependencyInjection;

namespace NovaCore.Accounts.Infrastructure.Setup;

internal static class EmailVerificationExtensions
{
    /// <summary>
    /// Registers code delivery: through the notification service, or logged while that is off
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    internal static IServiceCollection AddEmailVerification(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var settings = configuration
            .GetSection(NotificationSettings.Section)
            .Get<NotificationSettings>() ?? new();
        if (settings.Enabled)
        {
            services
                .AddHttpContextAccessor()
                .AddScoped<IEmailVerificationService, NotificationEmailVerificationService>()
                .AddScoped<IInvitationSender, NotificationInvitationSender>()
                .AddOptions<InvitationSettings>()
                .Bind(configuration.GetSection(InvitationSettings.Section))
                .Validate(
                    x => Uri.IsWellFormedUriString(x.AcceptUrl, UriKind.Absolute),
                    "Invitations:AcceptUrl must be the address of the accept page while notifications are on")
                .ValidateOnStart();
        }
        else
        {
            services.AddSingleton<IEmailVerificationService, LoggingEmailVerificationService>();
            services.AddSingleton<IInvitationSender, LoggingInvitationSender>();
        }

        services.AddSingleton<IPasswordResetCodes, PasswordResetCodes>();

        return services;
    }
}
