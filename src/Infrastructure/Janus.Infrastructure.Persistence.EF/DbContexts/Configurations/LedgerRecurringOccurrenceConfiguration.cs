using Janus.Domain.Models.Core.Aggregate.LedgerRecurringRules;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class LedgerRecurringOccurrenceConfiguration : JanusConfiguration<LedgerRecurringOccurrence, Guid>
{
    protected override string GetTableName() => "ledger_recurring_occurrence";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<LedgerRecurringOccurrence> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_ledger_recurring_occurrence");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<LedgerRecurringOccurrence> builder, ColumnOrder order)
    {
        builder.Property(x => x.ScheduledOn)
            .HasColumnName("scheduled_on")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DATE");

        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("TINYINT UNSIGNED")
            .HasComment("Occurrence status (ref: LedgerRecurringOccurrenceStatus).");

        builder.Property(x => x.LedgerTransactionId)
            .HasColumnName("ledger_transaction_id")
            .HasColumnOrder(order.Next())
            .HasColumnType("BINARY(16)")
            .HasConversion(
                g => g.HasValue ? g.Value.ToByteArray() : null,
                b => b == null ? null : new Guid(b));

        builder.Property(x => x.AmountOverride)
            .HasColumnName("amount_override")
            .HasColumnOrder(order.Next())
            .HasColumnType("DECIMAL(28,8)");

        builder.Property(x => x.OccurredOnOverride)
            .HasColumnName("occurred_on_override")
            .HasColumnOrder(order.Next())
            .HasColumnType("DATE");

        builder.Property(x => x.MemoOverride)
            .HasColumnName("memo_override")
            .HasColumnOrder(order.Next())
            .HasMaxLength(512)
            .HasColumnType("varchar(512)");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<LedgerRecurringOccurrence> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.RuleId)
            .HasColumnName("rule_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<LedgerRecurringOccurrence> builder) { }

    protected override void ConfigureIndexes(EntityTypeBuilder<LedgerRecurringOccurrence> builder)
    {
        builder.HasIndex(x => x.LedgerId).HasDatabaseName("ix_ledger_recurring_occurrence_ledger_id");
        builder.HasIndex(x => new { x.LedgerId, x.RuleId }).HasDatabaseName("ix_ledger_recurring_occurrence_rule");
        builder.HasIndex(x => new { x.LedgerId, x.RuleId, x.ScheduledOn }).IsUnique().HasDatabaseName("ux_ledger_recurring_occurrence_rule_date");
        builder.HasIndex(x => new { x.Status, x.ScheduledOn }).HasDatabaseName("ix_ledger_recurring_occurrence_status_date");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<LedgerRecurringOccurrence> builder) =>
        builder.Ignore(x => x.DomainEvents);
}