using Janus.Domain.Models.Core.Aggregate.Ingestion.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class ReconciliationSessionLineConfiguration : JanusConfiguration<ReconciliationSessionLine, Guid>
{
    protected override string GetTableName() => "reconciliation_session_line";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<ReconciliationSessionLine> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_reconciliation_session_line");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<ReconciliationSessionLine> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerTransactionId)
            .HasColumnName("ledger_transaction_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.IsCleared)
            .HasColumnName("is_cleared")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("tinyint(1)");

        builder.Property(x => x.ClearedOn)
            .HasColumnName("cleared_on")
            .HasColumnOrder(order.Next())
            .HasColumnType("DATE");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<ReconciliationSessionLine> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.SessionId)
            .HasColumnName("session_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<ReconciliationSessionLine> builder) { }

    protected override void ConfigureIndexes(EntityTypeBuilder<ReconciliationSessionLine> builder)
    {
        builder.HasIndex(x => new { x.SessionId, x.LedgerTransactionId })
            .IsUnique()
            .HasDatabaseName("ux_reconciliation_session_line_session_transaction");

        builder.HasIndex(x => new { x.LedgerId, x.SessionId })
            .HasDatabaseName("ix_reconciliation_session_line_ledger_session");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<ReconciliationSessionLine> builder) { }
}