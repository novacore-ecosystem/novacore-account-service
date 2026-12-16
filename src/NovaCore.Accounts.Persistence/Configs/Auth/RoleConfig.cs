namespace NovaCore.Accounts.Persistence.Configs.Auth;

public sealed class RoleConfig : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("roles");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Name)
            .HasMaxLength(100)
            .IsRequired();

        builder
            .Property(x => x.Code)
            .HasConversion(
                x => x.Value,
                x => RoleCode.Create(x))
            .HasMaxLength(RoleCode.MaxLength)
            .IsRequired();

        builder
            .Property(x => x.Description)
            .HasMaxLength(500);

        builder
            .Property(x => x.IsStatic)
            .IsRequired();

        builder
            .Property(x => x.IsPublic)
            .IsRequired();

        builder
            .Property(x => x.IsDefault)
            .IsRequired();

        builder
            .HasMany(x => x.Translations)
            .WithOne()
            .HasForeignKey(x => x.Id)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasIndex(x => x.Code)
            .IsUnique();

        builder.ConfigureCommonFields();
    }
}
