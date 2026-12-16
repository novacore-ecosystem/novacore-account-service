namespace NovaCore.Accounts.Persistence.Configs.Auth;

public sealed class LoginHistoryConfig : IEntityTypeConfiguration<LoginHistory>
{
    public void Configure(EntityTypeBuilder<LoginHistory> builder)
    {
        builder.ToTable("login_histories");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.IpAddress)
            .HasConversion(
                x => x.Value,
                x => IpAddress.Create(x))
            .HasMaxLength(45)
            .IsRequired();

        builder
            .Property(x => x.UserAgent)
            .HasMaxLength(500);

        builder
            .Property(x => x.Result)
            .IsRequired();

        builder
            .HasOne<Account>()
            .WithMany()
            .HasForeignKey(x => x.AccountId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new { x.AccountId, x.AttemptedAt });

        builder.ConfigureCommonFields();
    }
}
