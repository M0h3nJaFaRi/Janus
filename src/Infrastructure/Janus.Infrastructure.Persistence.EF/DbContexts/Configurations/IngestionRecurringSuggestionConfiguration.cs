using Janus.Domain.Models.Core.Aggregate.Ingestion;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class IngestionRecurringSuggestionConfiguration : JanusConfiguration<IngestionRecurringSuggestion, Guid>
{
    protected override string GetTableName() => "ingestion_recurring_suggestion";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<IngestionRecurringSuggestion> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_ingestion_recurring_suggestion");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<IngestionRecurringSuggestion> builder, ColumnOrder order)
    {
        builder.Property(x => x.PatternKey)
            .HasColumnName("pattern_key")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasMaxLength(750)
            .HasColumnType("varchar(750)");

        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("TINYINT UNSIGNED")
            .HasComment("Suggestion status (ref: RecurringSuggestionStatus).");

        builder.Property(x => x.Kind)
            .HasColumnName("kind")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("TINYINT UNSIGNED")
            .HasComment("Posted transaction kind (ref: LedgerTransactionKind).");

        builder.Property(x => x.PrimaryAccountId)
            .HasColumnName("primary_account_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("bigint unsigned");

        builder.Property(x => x.CounterAccountId)
            .HasColumnName("counter_account_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("bigint unsigned");

        builder.Property(x => x.Memo)
            .HasColumnName("memo")
            .HasColumnOrder(order.Next())
            .HasMaxLength(500)
            .HasColumnType("varchar(500)");

        builder.Property(x => x.TypicalAmount)
            .HasColumnName("typical_amount")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DECIMAL(28,8)");

        builder.Property(x => x.CurrencyCode)
            .HasColumnName("currency_code")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasMaxLength(3)
            .HasColumnType("char(3)");

        builder.Property(x => x.CadenceDays)
            .HasColumnName("cadence_days")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("INT");

        builder.Property(x => x.OccurrenceCount)
            .HasColumnName("occurrence_count")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("INT");

        builder.Property(x => x.LastOccurredOn)
            .HasColumnName("last_occurred_on")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DATE");

        builder.Property(x => x.NextPredictedOn)
            .HasColumnName("next_predicted_on")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DATE");

        builder.Property(x => x.AmountToleranceRatio)
            .HasColumnName("amount_tolerance_ratio")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DECIMAL(28,8)");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<IngestionRecurringSuggestion> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasComment("Owning ledger.")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<IngestionRecurringSuggestion> builder) { }

    protected override void ConfigureIndexes(EntityTypeBuilder<IngestionRecurringSuggestion> builder)
    {
        builder.HasIndex(x => new { x.LedgerId, x.PatternKey })
            .IsUnique()
            .HasDatabaseName("ux_ingestion_recurring_suggestion_ledger_pattern");

        builder.HasIndex(x => new { x.LedgerId, x.Status, x.NextPredictedOn })
            .HasDatabaseName("ix_ingestion_recurring_suggestion_ledger_status_next");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<IngestionRecurringSuggestion> builder)
    {
        builder.Ignore(x => x.DomainEvents);
    }
}