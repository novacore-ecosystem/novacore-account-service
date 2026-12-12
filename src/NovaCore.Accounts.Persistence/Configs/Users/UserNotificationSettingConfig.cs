namespace NovaCore.Accounts.Persistence.Configs.Users;

public sealed class UserNotificationSettingConfig : IEntityTypeConfiguration<UserNotificationSetting>
{
    public void Configure(EntityTypeBuilder<UserNotificationSetting> builder)
    {
        builder.ToTable("user_notification_settings");

        builder.HasKey(x => x.UserId);

        builder.ConfigureCommonFields();
    }
}
