using Common.Domain.Core;
using Janus.Domain.Models.Core.Aggregate.Ledgers;
using Janus.Infrastructure.Persistence.EF.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class LedgerConfiguration : IEntityTypeConfiguration<Ledger>
{
    public void Configure(EntityTypeBuilder<Ledger> builder)
    {
        builder.ToTable("ledger");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id);

        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.BaseCurrencyCode).HasMaxLength(3).IsRequired().HasColumnType("char(3)");
        builder.Property(x => x.EncryptionMode).HasColumnType("tinyint unsigned");

        ConfigureAuditableColumns(builder);

        builder.Ignore(x => x.Members);
        builder.Ignore(x => x.DomainEvents);
    }

    internal static void ConfigureAuditableColumns<T>(EntityTypeBuilder<T> builder)
        where T : Entity<Guid>
    {
        builder.Property(x => x.CreatedAt).AsUtcDateTime();
        builder.Property(x => x.ModifiedAt).HasColumnName("updated_at").AsUtcDateTimeNullable();
        builder.Property(x => x.DeletedAt).AsUtcDateTimeNullable();
        builder.Property(x => x.CreatedBy).HasColumnType("bigint unsigned");
        builder.Property(x => x.ModifiedBy).HasColumnType("bigint unsigned");
        builder.Property(x => x.DeletedBy).HasColumnType("bigint unsigned");
        builder.Property(x => x.Version)
               .HasColumnName("row_version")
               .HasColumnType("bigint unsigned")
               .IsConcurrencyToken();
    }
}