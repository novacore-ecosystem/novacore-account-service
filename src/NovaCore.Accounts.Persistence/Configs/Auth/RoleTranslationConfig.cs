namespace NovaCore.Accounts.Persistence.Configs.Auth;

public sealed class RoleTranslationConfig : IEntityTypeConfiguration<RoleTranslation>
{
    public void Configure(EntityTypeBuilder<RoleTranslation> builder)
    {
        builder.ToTable("role_translations");

        builder.HasKey(x => new { x.Id, x.LanguageCode });

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.LanguageCode)
            .HasConversion(
                x => x.Value,
                x => LanguageCode.Create(x))
            .HasMaxLength(10)
            .IsRequired();

        builder
            .Property(x => x.DisplayName)
            .HasMaxLength(200)
            .IsRequired();

        builder
            .Property(x => x.Description)
            .HasMaxLength(1000);

        builder.ConfigureCommonFields();
    }
}
