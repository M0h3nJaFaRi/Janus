using Janus.Domain.Models.Core.Aggregate.BulkEdits.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class LedgerBulkEditChangeConfiguration : JanusConfiguration<LedgerBulkEditChange, Guid>
{
    protected override string GetTableName() => "ledger_bulk_edit_change";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<LedgerBulkEditChange> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_ledger_bulk_edit_change");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<LedgerBulkEditChange> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerTransactionId)
            .HasColumnName("ledger_transaction_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.BeforeStateJson)
            .HasColumnName("before_state_json")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("json")
            .HasComment("Snapshot before bulk edit (memo, splits, tags).");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<LedgerBulkEditChange> builder, ColumnOrder order)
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

    protected override void ConfigureRelationships(EntityTypeBuilder<LedgerBulkEditChange> builder) { }

    protected override void ConfigureIndexes(EntityTypeBuilder<LedgerBulkEditChange> builder)
    {
        builder.HasIndex(x => new { x.SessionId, x.LedgerTransactionId })
            .IsUnique()
            .HasDatabaseName("ux_ledger_bulk_edit_change_session_transaction");

        builder.HasIndex(x => new { x.LedgerId, x.SessionId })
            .HasDatabaseName("ix_ledger_bulk_edit_change_ledger_session");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<LedgerBulkEditChange> builder) { }
}