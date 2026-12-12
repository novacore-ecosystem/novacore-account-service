namespace NovaCore.Accounts.Persistence.Configs.Auth;

public sealed class PositionRoleConfig : IEntityTypeConfiguration<PositionRole>
{
    public void Configure(EntityTypeBuilder<PositionRole> builder)
    {
        builder.ToTable("position_roles");

        builder.HasKey(x => new { x.PositionId, x.RoleId });

        builder.HasOne<Role>()
            .WithMany()
            .HasForeignKey(x => x.RoleId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.RoleId);

        builder.ConfigureCommonFields();
    }
}
