namespace NovaCore.Accounts.Persistence.Configs.Auth;

public sealed class PermissionDefinitionConfig : IEntityTypeConfiguration<PermissionDefinition>
{
    public void Configure(EntityTypeBuilder<PermissionDefinition> builder)
    {
        builder.ToTable("permission_definitions");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.Key)
            .HasConversion(
                x => x.Value,
                x => PermissionKey.Create(x))
            .HasMaxLength(PermissionKey.MaxLength)
            .IsRequired();

        builder.Property(x => x.AllowedProviders)
            .IsRequired();

        builder.Property(x => x.IsSystemPermission)
            .IsRequired();

        builder.Property(x => x.Status)
            .IsRequired();

        builder.HasOne<PermissionGroup>()
            .WithMany()
            .HasForeignKey(x => x.PermissionGroupId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Translations)
            .WithOne()
            .HasForeignKey(x => x.Id)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.Key)
            .IsUnique();
        builder.HasIndex(x => x.PermissionGroupId);

        builder.ConfigureCommonFields();
    }
}
