namespace NovaCore.Accounts.Persistence.Configs.Auth;

public sealed class DeviceConfig : IEntityTypeConfiguration<Device>
{
    public void Configure(EntityTypeBuilder<Device> builder)
    {
        builder.ToTable("devices");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Fingerprint)
            .HasMaxLength(200)
            .IsRequired();

        builder
            .Property(x => x.DeviceName)
            .HasMaxLength(200)
            .IsRequired();

        builder
            .Property(x => x.DeviceType)
            .IsRequired();

        builder
            .Property(x => x.Platform)
            .HasMaxLength(100);

        builder
            .HasOne<Account>()
            .WithMany()
            .HasForeignKey(x => x.AccountId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasIndex(x => new { x.AccountId, x.Fingerprint })
            .IsUnique();

        builder.ConfigureCommonFields();
    }
}
