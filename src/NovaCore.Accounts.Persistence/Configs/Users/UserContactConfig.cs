namespace NovaCore.Accounts.Persistence.Configs.Users;

public sealed class UserContactConfig : IEntityTypeConfiguration<UserContact>
{
    public void Configure(EntityTypeBuilder<UserContact> builder)
    {
        builder.ToTable("user_contacts");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.ContactType)
            .IsRequired();

        builder
            .Property(x => x.Value)
            .HasMaxLength(200)
            .IsRequired();

        builder
            .Property(x => x.Label)
            .HasMaxLength(100);

        builder
            .HasIndex(x => new { x.UserId, x.ContactType, x.Value })
            .IsUnique();
        builder.HasIndex(x => new { x.ContactType, x.Value });

        builder.ConfigureCommonFields();
    }
}
