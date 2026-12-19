namespace NovaCore.Accounts.Persistence.Configs.Auth;

public sealed class SessionConfig : IEntityTypeConfiguration<Session>
{
    public void Configure(EntityTypeBuilder<Session> builder)
    {
        builder.ToTable("sessions");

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
            .Property(x => x.Status)
            .IsRequired();

        builder
            .HasOne<Account>()
            .WithMany()
            .HasForeignKey(x => x.AccountId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne<Device>()
            .WithMany()
            .HasForeignKey(x => x.DeviceId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(x => new { x.AccountId, x.Status });

        builder.ConfigureCommonFields();
    }
}
