using Janus.Domain.Models.Core.Aggregate.Obligations.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class ObligationChequeConfiguration : JanusConfiguration<ObligationCheque, Guid>
{
    protected override string GetTableName() => "obligation_cheque";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<ObligationCheque> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_obligation_cheque");

        builder.Property(x => x.Id)
            .HasColumnName("obligation_id")
            .HasColumnOrder(order.Next())
            .HasComment("Shared PK/FK to obligation.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<ObligationCheque> builder, ColumnOrder order)
    {
        builder.Property(x => x.Kind)
            .HasColumnName("kind")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("TINYINT UNSIGNED");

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

        builder.Property(x => x.SayadId)
            .HasColumnName("sayad_id")
            .HasColumnOrder(order.Next())
            .HasMaxLength(16)
            .HasColumnType("varchar(16)");

        builder.Property(x => x.BankName)
            .HasColumnName("bank_name")
            .HasColumnOrder(order.Next())
            .HasMaxLength(128)
            .HasColumnType("varchar(128)");

        builder.Property(x => x.ChequeNumber)
            .HasColumnName("cheque_number")
            .HasColumnOrder(order.Next())
            .HasMaxLength(32)
            .HasColumnType("varchar(32)");

        builder.Property(x => x.ChequeBookId)
            .HasColumnName("cheque_book_id")
            .HasColumnOrder(order.Next())
            .HasColumnType("BINARY(16)")
            .HasConversion(
                g => g.HasValue ? g.Value.ToByteArray() : null,
                b => b == null ? null : new Guid(b));

        builder.Property(x => x.ChequeLeafId)
            .HasColumnName("cheque_leaf_id")
            .HasColumnOrder(order.Next())
            .HasColumnType("BINARY(16)")
            .HasConversion(
                g => g.HasValue ? g.Value.ToByteArray() : null,
                b => b == null ? null : new Guid(b));

        builder.Property(x => x.IssuedStatus)
            .HasColumnName("issued_status")
            .HasColumnOrder(order.Next())
            .HasColumnType("TINYINT UNSIGNED");

        builder.Property(x => x.ReceivedStatus)
            .HasColumnName("received_status")
            .HasColumnOrder(order.Next())
            .HasColumnType("TINYINT UNSIGNED");

        builder.Property(x => x.ClearedOn)
            .HasColumnName("cleared_on")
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

    protected override void ConfigureForeignKeys(EntityTypeBuilder<ObligationCheque> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<ObligationCheque> builder) { }

    protected override void ConfigureIndexes(EntityTypeBuilder<ObligationCheque> builder)
    {
        builder.HasIndex(x => x.LedgerId)
            .HasDatabaseName("ix_obligation_cheque_ledger_id");

        builder.HasIndex(x => new { x.LedgerId, x.DueOn })
            .HasDatabaseName("ix_obligation_cheque_ledger_due_on");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<ObligationCheque> builder)
    {
        builder.Ignore(x => x.ObligationId);
        builder.Ignore(x => x.DomainEvents);
    }
}