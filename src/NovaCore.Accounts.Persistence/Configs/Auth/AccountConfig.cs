namespace NovaCore.Accounts.Persistence.Configs.Auth;

public sealed class AccountConfig : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.ToTable("accounts");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Username)
            .HasMaxLength(100)
            .IsRequired();

        builder
            .Property(x => x.Email)
            .HasConversion(
                x => x.Value,
                x => Email.Create(x))
            .HasMaxLength(100)
            .IsRequired();

        builder
            .Property(x => x.EmailConfirmed)
            .IsRequired();

        builder
            .Property(x => x.PendingEmail)
            .HasConversion(
                x => x == null ? null : x.Value,
                x => x == null ? null : Email.Create(x))
            .HasMaxLength(100);

        builder
            .Property(x => x.EmailVerificationCodeHash)
            .HasMaxLength(500);

        builder.Property(x => x.EmailVerificationExpiresAt);

        builder
            .Property(x => x.PasswordHash)
            .HasMaxLength(500)
            .IsRequired();

        builder
            .Property(x => x.Status)
            .IsRequired();

        builder
            .Property(x => x.Level)
            .IsRequired();

        builder
            .Property(x => x.AuthVersion)
            .IsRequired();

        builder
            .HasMany(x => x.Roles)
            .WithOne()
            .HasForeignKey(x => x.AccountId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasMany(x => x.PasswordHistories)
            .WithOne()
            .HasForeignKey(x => x.AccountId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasIndex(x => x.Username)
            .IsUnique();
        builder
            .HasIndex(x => x.Email)
            .IsUnique();
        builder.HasIndex(x => x.Status);

        builder.ConfigureCommonFields();
    }
}
