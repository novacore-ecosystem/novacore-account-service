using Microsoft.EntityFrameworkCore.ChangeTracking;
using NovaCore.BuildingBlock.Domain.Metadata;

namespace NovaCore.Accounts.Persistence.Configs.Auth;

public sealed class AccountAppConfig : IEntityTypeConfiguration<AccountApp>
{
    public void Configure(EntityTypeBuilder<AccountApp> builder)
    {
        builder.ToTable("account_apps");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Status)
            .IsRequired();

        builder
            .Property(x => x.PasswordHash)
            .HasMaxLength(500);

        builder
            .Property(x => x.VerificationCodeHash)
            .HasMaxLength(200);

        builder
            .Property(x => x.Metadata)
            .HasConversion(
                x => x.ToJson(),
                x => MetadataBase.FromJson<AccountAppMetadata>(x),
                new ValueComparer<AccountAppMetadata>(
                    (a, b) => a!.ToJson() == b!.ToJson(),
                    x => x.ToJson().GetHashCode(),
                    x => MetadataBase.FromJson<AccountAppMetadata>(x.ToJson())))
            .HasColumnType("jsonb")
            .IsRequired();

        builder
            .HasOne<Account>()
            .WithMany()
            .HasForeignKey(x => x.AccountId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasIndex(x => new { x.AccountId, x.AppId })
            .IsUnique();

        builder.ConfigureCommonFields();
    }
}
