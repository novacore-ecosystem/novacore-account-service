namespace NovaCore.Accounts.Persistence.Configs.Users;

public sealed class UserConfig : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Username)
            .HasMaxLength(100)
            .IsRequired();

        builder
            .Property(x => x.DisplayName)
            .HasMaxLength(200)
            .IsRequired();

        builder
            .Property(x => x.Status)
            .IsRequired();

        builder
            .Property(x => x.UserType)
            .IsRequired();

        builder
            .Property(x => x.IsProfileCompleted)
            .IsRequired();

        builder
            .Property(x => x.IsDeleted)
            .IsRequired();

        builder
            .HasOne(x => x.Profile)
            .WithOne()
            .HasForeignKey<UserProfile>(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(x => x.Avatar)
            .WithOne()
            .HasForeignKey<UserAvatar>(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(x => x.Setting)
            .WithOne()
            .HasForeignKey<UserSetting>(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(x => x.NotificationSetting)
            .WithOne()
            .HasForeignKey<UserNotificationSetting>(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(x => x.PrivacySetting)
            .WithOne()
            .HasForeignKey<UserPrivacySetting>(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasMany(x => x.Contacts)
            .WithOne()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasMany(x => x.Addresses)
            .WithOne()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasMany(x => x.Verifications)
            .WithOne()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasIndex(x => x.Username)
            .IsUnique();
        builder.HasIndex(x => x.Status);

        builder.ConfigureCommonFields();
    }
}
