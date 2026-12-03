using Janus.Domain.Models.Core.Aggregate.BudgetMonthLocks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class BudgetMonthLockConfiguration : JanusConfiguration<BudgetMonthLock, Guid>
{
    protected override string GetTableName() => "budget_month_lock";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<BudgetMonthLock> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_budget_month_lock");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<BudgetMonthLock> builder, ColumnOrder order)
    {
        builder.Property(x => x.BudgetPeriodId)
            .HasColumnName("budget_period_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasComment("Budget period under lock.")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("TINYINT UNSIGNED")
            .HasComment("Open vs locked (ref: BudgetMonthLockStatus).");

        builder.Property(x => x.LockedAtUtc)
            .HasColumnName("locked_at_utc")
            .HasColumnOrder(order.Next())
            .IsRequired(false)
            .HasColumnType("datetime(6)")
            .HasComment("Last lock timestamp UTC.");

        builder.Property(x => x.UnlockedAtUtc)
            .HasColumnName("unlocked_at_utc")
            .HasColumnOrder(order.Next())
            .IsRequired(false)
            .HasColumnType("datetime(6)")
            .HasComment("Last unlock timestamp UTC.");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<BudgetMonthLock> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasComment("Owning ledger.")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<BudgetMonthLock> builder) { }

    protected override void ConfigureIndexes(EntityTypeBuilder<BudgetMonthLock> builder)
    {
        builder.HasIndex(x => new { x.LedgerId, x.BudgetPeriodId })
            .IsUnique()
            .HasDatabaseName("ux_budget_month_lock_ledger_period");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<BudgetMonthLock> builder) =>
        builder.Ignore(x => x.DomainEvents);
}