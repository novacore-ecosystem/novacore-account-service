namespace NovaCore.Accounts.Persistence.Configs.Users;

public sealed class UserProfileConfig : IEntityTypeConfiguration<UserProfile>
{
    public void Configure(EntityTypeBuilder<UserProfile> builder)
    {
        builder.ToTable("user_profiles");

        builder.HasKey(x => x.UserId);

        builder.OwnsOne(
            x => x.PersonalName,
            name =>
            {
                name
                    .Property(x => x.FirstName)
                    .HasColumnName("first_name")
                    .HasMaxLength(100)
                    .IsRequired();

                name
                    .Property(x => x.MiddleName)
                    .HasColumnName("middle_name")
                    .HasMaxLength(100);

                name
                    .Property(x => x.LastName)
                    .HasColumnName("last_name")
                    .HasMaxLength(100)
                    .IsRequired();

                name
                    .Property(x => x.FullName)
                    .HasColumnName("full_name")
                    .HasMaxLength(300)
                    .IsRequired();
            });

        builder
            .Navigation(x => x.PersonalName)
            .IsRequired();

        builder
            .Property(x => x.Gender)
            .IsRequired();

        builder
            .Property(x => x.Biography)
            .HasMaxLength(2000)
            .IsRequired();

        builder
            .Property(x => x.Occupation)
            .HasMaxLength(200);

        builder
            .Property(x => x.Company)
            .HasMaxLength(200);

        builder
            .Property(x => x.Website)
            .HasMaxLength(500);

        builder
            .Property(x => x.Language)
            .HasConversion(
                x => x == null ? null : x.Value,
                x => x == null
                    ? null
                    : LanguageCode.Create(x))
            .HasMaxLength(10);

        builder
            .Property(x => x.TimeZone)
            .HasMaxLength(50);

        builder
            .Property(x => x.CountryCode)
            .HasMaxLength(2);

        builder.ConfigureCommonFields();
    }
}
