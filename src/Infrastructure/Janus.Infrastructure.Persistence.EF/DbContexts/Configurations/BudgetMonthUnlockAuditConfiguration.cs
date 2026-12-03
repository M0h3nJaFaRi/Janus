using Janus.Domain.Models.Core.Aggregate.BudgetMonthLocks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class BudgetMonthUnlockAuditConfiguration : JanusConfiguration<BudgetMonthUnlockAudit, Guid>
{
    protected override string GetTableName() => "budget_month_unlock_audit";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<BudgetMonthUnlockAudit> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_budget_month_unlock_audit");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<BudgetMonthUnlockAudit> builder, ColumnOrder order)
    {
        builder.Property(x => x.BudgetMonthLockId)
            .HasColumnName("budget_month_lock_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasComment("Parent lock row.")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.BudgetPeriodId)
            .HasColumnName("budget_period_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasComment("Unlocked budget period.")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.Reason)
            .HasColumnName("reason")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasMaxLength(512)
            .HasColumnType("varchar(512)")
            .HasComment("Operator justification.");

        builder.Property(x => x.UnlockedAtUtc)
            .HasColumnName("unlocked_at_utc")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("datetime(6)")
            .HasComment("Unlock effective time UTC.");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<BudgetMonthUnlockAudit> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasComment("Owning ledger.")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<BudgetMonthUnlockAudit> builder) { }

    protected override void ConfigureIndexes(EntityTypeBuilder<BudgetMonthUnlockAudit> builder)
    {
        builder.HasIndex(x => new { x.LedgerId, x.BudgetPeriodId })
            .HasDatabaseName("ix_budget_month_unlock_audit_ledger_period");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<BudgetMonthUnlockAudit> builder) =>
        builder.Ignore(x => x.DomainEvents);
}