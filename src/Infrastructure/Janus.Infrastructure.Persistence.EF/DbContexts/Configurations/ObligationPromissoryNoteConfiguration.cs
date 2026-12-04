using Janus.Domain.Models.Core.Aggregate.Obligations.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class ObligationPromissoryNoteConfiguration : JanusConfiguration<ObligationPromissoryNote, Guid>
{
    protected override string GetTableName() => "obligation_promissory_note";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<ObligationPromissoryNote> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_obligation_promissory_note");

        builder.Property(x => x.Id)
            .HasColumnName("obligation_id")
            .HasColumnOrder(order.Next())
            .HasComment("Shared PK/FK to obligation.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<ObligationPromissoryNote> builder, ColumnOrder order)
    {
        builder.Property(x => x.DueOn)
            .HasColumnName("due_on")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DATE");

        builder.Property(x => x.Amount)
            .HasColumnName("amount")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DECIMAL(28,8)");

        builder.Property(x => x.CounterpartyName)
            .HasColumnName("counterparty_name")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasMaxLength(128)
            .HasColumnType("varchar(128)");

        builder.Property(x => x.SerialNumber)
            .HasColumnName("serial_number")
            .HasColumnOrder(order.Next())
            .HasMaxLength(64)
            .HasColumnType("varchar(64)");

        builder.Property(x => x.PayableStatus)
            .HasColumnName("payable_status")
            .HasColumnOrder(order.Next())
            .HasColumnType("TINYINT UNSIGNED");

        builder.Property(x => x.ReceivableStatus)
            .HasColumnName("receivable_status")
            .HasColumnOrder(order.Next())
            .HasColumnType("TINYINT UNSIGNED");

        builder.Property(x => x.SettledOn)
            .HasColumnName("settled_on")
            .HasColumnOrder(order.Next())
            .HasColumnType("DATE");

        builder.Property(x => x.JournalEntryId)
            .HasColumnName("journal_entry_id")
            .HasColumnOrder(order.Next())
            .HasColumnType("BINARY(16)")
            .HasConversion(
                g => g.HasValue ? g.Value.ToByteArray() : null,
                b => b == null ? null : new Guid(b));

        builder.Property(x => x.LedgerTransactionId)
            .HasColumnName("ledger_transaction_id")
            .HasColumnOrder(order.Next())
            .HasColumnType("BINARY(16)")
            .HasConversion(
                g => g.HasValue ? g.Value.ToByteArray() : null,
                b => b == null ? null : new Guid(b));
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<ObligationPromissoryNote> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<ObligationPromissoryNote> builder) { }

    protected override void ConfigureIndexes(EntityTypeBuilder<ObligationPromissoryNote> builder)
    {
        builder.HasIndex(x => x.LedgerId)
            .HasDatabaseName("ix_obligation_promissory_note_ledger_id");

        builder.HasIndex(x => new { x.LedgerId, x.DueOn })
            .HasDatabaseName("ix_obligation_promissory_note_ledger_due_on");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<ObligationPromissoryNote> builder)
    {
        builder.Ignore(x => x.ObligationId);
        builder.Ignore(x => x.DomainEvents);
    }
}