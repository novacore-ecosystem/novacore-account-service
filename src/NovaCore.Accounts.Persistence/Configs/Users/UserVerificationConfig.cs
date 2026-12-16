namespace NovaCore.Accounts.Persistence.Configs.Users;

public sealed class UserVerificationConfig : IEntityTypeConfiguration<UserVerification>
{
    public void Configure(EntityTypeBuilder<UserVerification> builder)
    {
        builder.ToTable("user_verifications");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.VerificationType)
            .IsRequired();

        builder
            .Property(x => x.VerificationStatus)
            .IsRequired();

        builder
            .Property(x => x.Note)
            .HasMaxLength(500);

        builder.HasIndex(x => new
        {
            x.UserId,
            x.VerificationType,
            x.VerificationStatus,
        });

        builder.ConfigureCommonFields();
    }
}
