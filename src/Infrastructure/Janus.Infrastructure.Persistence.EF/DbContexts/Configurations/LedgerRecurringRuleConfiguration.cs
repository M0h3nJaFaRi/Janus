using Janus.Domain.Models.Core.Aggregate.LedgerRecurringRules;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class LedgerRecurringRuleConfiguration : JanusConfiguration<LedgerRecurringRule, Guid>
{
    protected override string GetTableName() => "ledger_recurring_rule";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<LedgerRecurringRule> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_ledger_recurring_rule");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<LedgerRecurringRule> builder, ColumnOrder order)
    {
        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasMaxLength(128)
            .HasColumnType("varchar(128)");

        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("TINYINT UNSIGNED")
            .HasComment("Rule status (ref: LedgerRecurringRuleStatus).");

        builder.Property(x => x.TransactionKind)
            .HasColumnName("transaction_kind")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("TINYINT UNSIGNED")
            .HasComment("Posted transaction kind (ref: LedgerTransactionKind).");

        builder.Property(x => x.Amount)
            .HasColumnName("amount")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DECIMAL(28,8)");

        builder.Property(x => x.CurrencyCode)
            .HasColumnName("currency_code")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasMaxLength(3)
            .HasColumnType("char(3)");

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
            .HasMaxLength(512)
            .HasColumnType("varchar(512)");

        builder.Property(x => x.CategoryId)
            .HasColumnName("category_id")
            .HasColumnOrder(order.Next())
            .HasColumnType("BINARY(16)")
            .HasConversion(
                g => g.HasValue ? g.Value.ToByteArray() : null,
                b => b == null ? null : new Guid(b));

        builder.Property(x => x.ExchangeRate)
            .HasColumnName("exchange_rate")
            .HasColumnOrder(order.Next())
            .HasColumnType("DECIMAL(28,8)");

        builder.Property(x => x.ScheduleStartOn)
            .HasColumnName("schedule_start_on")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DATE");

        builder.Property(x => x.ScheduleEndOn)
            .HasColumnName("schedule_end_on")
            .HasColumnOrder(order.Next())
            .HasColumnType("DATE");

        builder.Property(x => x.Frequency)
            .HasColumnName("frequency")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("TINYINT UNSIGNED")
            .HasComment("Recurrence frequency (ref: LedgerRecurringFrequency).");

        builder.Property(x => x.Interval)
            .HasColumnName("interval_units")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("SMALLINT UNSIGNED");

        builder.Property(x => x.DayOfWeek)
            .HasColumnName("day_of_week")
            .HasColumnOrder(order.Next())
            .HasColumnType("TINYINT UNSIGNED")
            .HasConversion(
                d => d.HasValue ? (byte?)d.Value : null,
                b => b.HasValue ? (DayOfWeek?)b.Value : null);

        builder.Property(x => x.DayOfMonth)
            .HasColumnName("day_of_month")
            .HasColumnOrder(order.Next())
            .HasColumnType("TINYINT UNSIGNED");

        builder.Property(x => x.MonthOfYear)
            .HasColumnName("month_of_year")
            .HasColumnOrder(order.Next())
            .HasColumnType("TINYINT UNSIGNED");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<LedgerRecurringRule> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<LedgerRecurringRule> builder) { }

    protected override void ConfigureIndexes(EntityTypeBuilder<LedgerRecurringRule> builder)
    {
        builder.HasIndex(x => x.LedgerId).HasDatabaseName("ix_ledger_recurring_rule_ledger_id");
        builder.HasIndex(x => new { x.LedgerId, x.Name }).IsUnique().HasDatabaseName("ux_ledger_recurring_rule_ledger_name");
        builder.HasIndex(x => x.Status).HasDatabaseName("ix_ledger_recurring_rule_status");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<LedgerRecurringRule> builder) =>
        builder.Ignore(x => x.DomainEvents);
}