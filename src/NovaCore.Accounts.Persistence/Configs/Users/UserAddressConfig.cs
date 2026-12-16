namespace NovaCore.Accounts.Persistence.Configs.Users;

public sealed class UserAddressConfig : IEntityTypeConfiguration<UserAddress>
{
    public void Configure(EntityTypeBuilder<UserAddress> builder)
    {
        builder.ToTable("user_addresses");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Label)
            .HasMaxLength(100)
            .IsRequired();

        builder.OwnsOne(
            x => x.Receiver,
            receiver =>
            {
                receiver
                    .Property(x => x.FullName)
                    .HasColumnName("receiver_full_name")
                    .HasMaxLength(200)
                    .IsRequired();

                receiver
                    .Property(x => x.PhoneNumber)
                    .HasColumnName("receiver_phone_number")
                    .HasMaxLength(20)
                    .IsRequired();

                receiver
                    .Property(x => x.Company)
                    .HasColumnName("receiver_company")
                    .HasMaxLength(200);
            });

        builder
            .Navigation(x => x.Receiver)
            .IsRequired();

        builder.OwnsOne(
            x => x.Address,
            address =>
            {
                address
                    .Property(x => x.Country)
                    .HasColumnName("country")
                    .HasMaxLength(100)
                    .IsRequired();

                address
                    .Property(x => x.Province)
                    .HasColumnName("province")
                    .HasMaxLength(100);

                address
                    .Property(x => x.District)
                    .HasColumnName("district")
                    .HasMaxLength(100);

                address
                    .Property(x => x.Ward)
                    .HasColumnName("ward")
                    .HasMaxLength(100);

                address
                    .Property(x => x.Street)
                    .HasColumnName("street")
                    .HasMaxLength(300)
                    .IsRequired();

                address
                    .Property(x => x.PostalCode)
                    .HasColumnName("postal_code")
                    .HasMaxLength(20);
            });

        builder
            .Navigation(x => x.Address)
            .IsRequired();

        builder.OwnsOne(
            x => x.GeoLocation,
            geo =>
            {
                geo
                    .Property(x => x.Latitude)
                    .HasColumnName("latitude")
                    .HasColumnType("numeric(9,6)");

                geo
                    .Property(x => x.Longitude)
                    .HasColumnName("longitude")
                    .HasColumnType("numeric(9,6)");
            });

        builder
            .Property(x => x.Building)
            .HasMaxLength(100);

        builder
            .Property(x => x.Apartment)
            .HasMaxLength(100);

        builder
            .Property(x => x.Floor)
            .HasMaxLength(50);

        builder
            .Property(x => x.DeliveryInstruction)
            .HasMaxLength(500);

        builder
            .Property(x => x.AddressType)
            .IsRequired();

        builder.HasIndex(x => x.UserId);

        builder.ConfigureCommonFields();
    }
}
