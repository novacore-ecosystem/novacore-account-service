namespace NovaCore.Accounts.Persistence.Configs.Users;

public sealed class UserSettingConfig : IEntityTypeConfiguration<UserSetting>
{
    public void Configure(EntityTypeBuilder<UserSetting> builder)
    {
        builder.ToTable("user_settings");

        builder.HasKey(x => x.UserId);

        builder
            .Property(x => x.Theme)
            .IsRequired();

        builder
            .Property(x => x.Language)
            .HasConversion(
                x => x == null ? null : x.Value,
                x => x == null
                    ? null
                    : LanguageCode.Create(x))
            .HasMaxLength(10);

        builder
            .Property(x => x.Currency)
            .HasMaxLength(3);

        builder
            .Property(x => x.TimeZone)
            .HasMaxLength(50);

        builder
            .Property(x => x.DateFormat)
            .HasMaxLength(30);

        builder
            .Property(x => x.TimeFormat)
            .IsRequired();

        builder
            .Property(x => x.FirstDayOfWeek)
            .IsRequired();

        builder
            .Property(x => x.DashboardLayout)
            .HasColumnType("jsonb");

        builder
            .Property(x => x.ItemsPerPage)
            .IsRequired();

        builder.ConfigureCommonFields();
    }
}
