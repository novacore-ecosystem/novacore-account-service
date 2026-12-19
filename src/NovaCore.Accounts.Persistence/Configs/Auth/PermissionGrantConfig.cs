namespace NovaCore.Accounts.Persistence.Configs.Auth;

public sealed class PermissionGrantConfig : IEntityTypeConfiguration<PermissionGrant>
{
    public void Configure(EntityTypeBuilder<PermissionGrant> builder)
    {
        builder.ToTable("permission_grants");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.ProviderName)
            .IsRequired();

        builder
            .Property(x => x.ProviderKey)
            .HasMaxLength(100)
            .IsRequired();

        builder
            .HasOne<PermissionDefinition>()
            .WithMany()
            .HasForeignKey(x => x.PermissionDefinitionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasIndex(x => new
            {
                x.PermissionDefinitionId,
                x.ProviderName,
                x.ProviderKey,
            })
            .IsUnique();
        builder.HasIndex(x => new { x.ProviderName, x.ProviderKey });

        builder.ConfigureCommonFields();
    }
}
