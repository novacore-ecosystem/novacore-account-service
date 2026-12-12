namespace NovaCore.Accounts.Persistence.Configs.Auth;

public sealed class AccountPositionConfig : IEntityTypeConfiguration<AccountPosition>
{
    public void Configure(EntityTypeBuilder<AccountPosition> builder)
    {
        builder.ToTable("account_positions");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.Status)
            .IsRequired();

        builder.HasOne<Position>()
            .WithMany()
            .HasForeignKey(x => x.PositionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.AccountId, x.PositionId });
        builder.HasIndex(x => x.PositionId);

        builder.ConfigureCommonFields();
    }
}
