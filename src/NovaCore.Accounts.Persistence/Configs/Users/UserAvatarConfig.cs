namespace NovaCore.Accounts.Persistence.Configs.Users;

public sealed class UserAvatarConfig : IEntityTypeConfiguration<UserAvatar>
{
    public void Configure(EntityTypeBuilder<UserAvatar> builder)
    {
        builder.ToTable("user_avatars");

        builder.HasKey(x => x.UserId);

        builder
            .Property(x => x.DisplayMode)
            .IsRequired();

        builder
            .Property(x => x.Version)
            .IsRequired();

        builder.ConfigureCommonFields();
    }
}
