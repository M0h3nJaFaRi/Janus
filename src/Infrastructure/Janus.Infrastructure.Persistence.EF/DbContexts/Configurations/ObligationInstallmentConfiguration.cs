using Janus.Domain.Models.Core.Aggregate.Obligations.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class ObligationInstallmentConfiguration : JanusConfiguration<ObligationInstallment, Guid>
{
    protected override string GetTableName() => "obligation_installment";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<ObligationInstallment> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_obligation_installment");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<ObligationInstallment> builder, ColumnOrder order)
    {
        builder.Property(x => x.SequenceNumber)
            .HasColumnName("sequence_number")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("INT");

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

        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("TINYINT UNSIGNED")
            .HasComment("Installment status (ref: InstallmentStatus).");

        builder.Property(x => x.PaidOn)
            .HasColumnName("paid_on")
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

        builder.Ignore(x => x.DomainEvents);
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<ObligationInstallment> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.ObligationId)
            .HasColumnName("obligation_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<ObligationInstallment> builder) { }

    protected override void ConfigureIndexes(EntityTypeBuilder<ObligationInstallment> builder)
    {
        builder.HasIndex(x => new { x.ObligationId, x.SequenceNumber })
            .IsUnique()
            .HasDatabaseName("ux_obligation_installment_obligation_sequence");

        builder.HasIndex(x => new { x.LedgerId, x.DueOn, x.Status })
            .HasDatabaseName("ix_obligation_installment_ledger_due_status");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<ObligationInstallment> builder) { }
}