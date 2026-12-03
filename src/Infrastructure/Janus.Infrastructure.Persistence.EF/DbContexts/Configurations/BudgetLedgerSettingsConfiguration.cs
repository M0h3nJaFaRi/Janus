using Janus.Domain.Models.Core.Aggregate.BudgetLedgerSettings;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class BudgetLedgerSettingsConfiguration : JanusConfiguration<BudgetLedgerSettings, Guid>
{
    protected override string GetTableName() => "budget_ledger_settings";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<BudgetLedgerSettings> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_budget_ledger_settings");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key; equals ledger id.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<BudgetLedgerSettings> builder, ColumnOrder order)
    {
        builder.Property(x => x.CalendarKind)
            .HasColumnName("calendar_kind")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("TINYINT UNSIGNED")
            .HasComment("Budget period calendar (ref: BudgetPeriodCalendarKind).");

        builder.Property(x => x.EmergencyFundMonthlyBaseline)
            .HasColumnName("emergency_fund_monthly_baseline")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DECIMAL(28,8)")
            .HasComment("Monthly expense baseline for emergency fund.");

        builder.Property(x => x.EmergencyFundTargetMonths)
            .HasColumnName("emergency_fund_target_months")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("INT UNSIGNED")
            .HasComment("Months of expenses to target.");

        builder.Property(x => x.EmergencyFundGoalId)
            .HasColumnName("emergency_fund_goal_id")
            .HasColumnOrder(order.Next())
            .HasColumnType("BINARY(16)")
            .HasComment("Linked emergency savings goal.")
            .HasConversion(
                g => g.HasValue ? g.Value.ToByteArray() : null,
                b => b == null ? null : new Guid(b));
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<BudgetLedgerSettings> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasComment("Owning ledger.")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<BudgetLedgerSettings> builder) { }

    protected override void ConfigureIndexes(EntityTypeBuilder<BudgetLedgerSettings> builder)
    {
        builder.HasIndex(x => x.LedgerId)
            .IsUnique()
            .HasDatabaseName("ux_budget_ledger_settings_ledger_id");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<BudgetLedgerSettings> builder) =>
        builder.Ignore(x => x.DomainEvents);
}