namespace NovaCore.Accounts.Persistence.Configs.Users;

public sealed class UserPrivacySettingConfig : IEntityTypeConfiguration<UserPrivacySetting>
{
    public void Configure(EntityTypeBuilder<UserPrivacySetting> builder)
    {
        builder.ToTable("user_privacy_settings");

        builder.HasKey(x => x.UserId);

        builder.ConfigureCommonFields();
    }
}
