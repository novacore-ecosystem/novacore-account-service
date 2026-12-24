namespace NovaCore.Accounts.Persistence.Configs.Auth;

public sealed class AppRegistrationRoleConfig : IEntityTypeConfiguration<AppRegistrationRole>
{
    public void Configure(EntityTypeBuilder<AppRegistrationRole> builder)
    {
        builder.ToTable("app_registration_roles");

        builder.HasKey(x => new { x.AppId, x.RoleId });

        builder
            .HasOne<Role>()
            .WithMany()
            .HasForeignKey(x => x.RoleId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.RoleId);

        builder.ConfigureCommonFields();
    }
}
