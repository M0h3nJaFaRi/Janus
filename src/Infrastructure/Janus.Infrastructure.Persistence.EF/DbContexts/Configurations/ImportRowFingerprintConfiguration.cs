using Janus.Domain.Models.Core.Aggregate.Ingestion;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class ImportRowFingerprintConfiguration : JanusConfiguration<ImportRowFingerprint, Guid>
{
    protected override string GetTableName() => "import_row_fingerprint";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<ImportRowFingerprint> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_import_row_fingerprint");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<ImportRowFingerprint> builder, ColumnOrder order)
    {
        builder.Property(x => x.ContentHash)
            .HasColumnName("content_hash")
            .HasColumnOrder(order.Next())
            .HasMaxLength(64)
            .IsRequired()
            .HasColumnType("char(64)");

        builder.Property(x => x.SourceRowNumber)
            .HasColumnName("source_row_number")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("INT");

        builder.Property(x => x.LedgerTransactionId)
            .HasColumnName("ledger_transaction_id")
            .HasColumnOrder(order.Next())
            .IsRequired(false)
            .HasColumnType("BINARY(16)")
            .HasConversion(
                g => g == null ? null : g.Value.ToByteArray(),
                b => b == null ? null : new Guid(b));
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<ImportRowFingerprint> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<ImportRowFingerprint> builder) { }

    protected override void ConfigureIndexes(EntityTypeBuilder<ImportRowFingerprint> builder)
    {
        builder.HasIndex(x => new { x.LedgerId, x.ContentHash })
            .IsUnique()
            .HasDatabaseName("ux_import_row_fingerprint_ledger_hash");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<ImportRowFingerprint> builder) { }
}