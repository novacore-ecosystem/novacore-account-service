namespace NovaCore.Accounts.Persistence.Configs.Auth;

public sealed class PermissionGroupConfig : IEntityTypeConfiguration<PermissionGroup>
{
    public void Configure(EntityTypeBuilder<PermissionGroup> builder)
    {
        builder.ToTable("permission_groups");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Code)
            .HasConversion(
                x => x.Value,
                x => PermissionGroupCode.Create(x))
            .HasMaxLength(PermissionGroupCode.MaxLength)
            .IsRequired();

        builder
            .Property(x => x.SortOrder)
            .IsRequired();

        builder
            .HasIndex(x => x.Code)
            .IsUnique();

        builder.ConfigureCommonFields();
    }
}
