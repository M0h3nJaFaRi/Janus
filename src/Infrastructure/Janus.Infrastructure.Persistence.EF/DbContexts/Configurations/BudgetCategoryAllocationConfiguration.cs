using Janus.Domain.Models.Core.Aggregate.BudgetPeriods;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class BudgetCategoryAllocationConfiguration : JanusConfiguration<BudgetCategoryAllocation, Guid>
{
    protected override string GetTableName() => "budget_category_allocation";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<BudgetCategoryAllocation> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_budget_category_allocation");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<BudgetCategoryAllocation> builder, ColumnOrder order)
    {
        builder.Property(x => x.PlannedAmount)
            .HasColumnName("planned_amount")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DECIMAL(28,8)")
            .HasComment("Planned cap in currency.");

        builder.Property(x => x.CurrencyCode)
            .HasColumnName("currency_code")
            .HasColumnOrder(order.Next())
            .HasMaxLength(3)
            .IsRequired()
            .HasColumnType("char(3)")
            .HasComment("ISO 4217 for planned amount.");

        builder.Property(x => x.RolloverPolicy)
            .HasColumnName("rollover_policy")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("TINYINT UNSIGNED")
            .HasComment("Rollover policy for next period.");

        builder.Property(x => x.RolloverCarryIn)
            .HasColumnName("rollover_carry_in")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DECIMAL(28,8)")
            .HasComment("Carry applied at period start.");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<BudgetCategoryAllocation> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasComment("Owning ledger.")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.BudgetPeriodId)
            .HasColumnName("budget_period_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasComment("Parent budget period.")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.CategoryId)
            .HasColumnName("category_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasComment("Transaction category.")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<BudgetCategoryAllocation> builder)
    {
        builder.HasOne<BudgetPeriod>()
            .WithMany()
            .HasForeignKey(x => x.BudgetPeriodId)
            .HasConstraintName("fk_budget_category_allocation_budget_period_id")
            .OnDelete(DeleteBehavior.Restrict);
    }

    protected override void ConfigureIndexes(EntityTypeBuilder<BudgetCategoryAllocation> builder)
    {
        builder.HasIndex(x => new { x.LedgerId, x.BudgetPeriodId, x.CategoryId })
            .IsUnique()
            .HasDatabaseName("ux_budget_category_allocation_period_category");

        builder.HasIndex(x => x.BudgetPeriodId)
            .HasDatabaseName("ix_budget_category_allocation_budget_period_id");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<BudgetCategoryAllocation> builder) =>
        builder.Ignore(x => x.DomainEvents);
}