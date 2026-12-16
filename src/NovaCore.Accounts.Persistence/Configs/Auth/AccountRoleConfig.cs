namespace NovaCore.Accounts.Persistence.Configs.Auth;

public sealed class AccountRoleConfig : IEntityTypeConfiguration<AccountRole>
{
    public void Configure(EntityTypeBuilder<AccountRole> builder)
    {
        builder.ToTable("account_roles");

        builder.HasKey(x => new { x.AccountId, x.RoleId });

        builder
            .HasOne<Role>()
            .WithMany()
            .HasForeignKey(x => x.RoleId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.RoleId);

        builder.ConfigureCommonFields();
    }
}
