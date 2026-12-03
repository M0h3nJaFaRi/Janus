using Janus.Domain.Models.Core.Aggregate.BudgetGoals;
using Janus.Domain.Models.Core.Aggregate.BudgetPeriods;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class BudgetGoalPeriodContributionConfiguration : JanusConfiguration<BudgetGoalPeriodContribution, Guid>
{
    protected override string GetTableName() => "budget_goal_period_contribution";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<BudgetGoalPeriodContribution> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_budget_goal_period_contribution");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<BudgetGoalPeriodContribution> builder, ColumnOrder order)
    {
        builder.Property(x => x.AssignedAmount)
            .HasColumnName("assigned_amount")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DECIMAL(28,8)");

        builder.Property(x => x.CurrencyCode)
            .HasColumnName("currency_code")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasMaxLength(3)
            .HasColumnType("char(3)");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<BudgetGoalPeriodContribution> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.BudgetPeriodId)
            .HasColumnName("budget_period_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.BudgetSavingsGoalId)
            .HasColumnName("budget_savings_goal_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<BudgetGoalPeriodContribution> builder)
    {
        builder.HasOne<BudgetPeriod>()
            .WithMany()
            .HasForeignKey(x => x.BudgetPeriodId)
            .HasConstraintName("fk_budget_goal_period_contribution_budget_period_id")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<BudgetSavingsGoal>()
            .WithMany()
            .HasForeignKey(x => x.BudgetSavingsGoalId)
            .HasConstraintName("fk_budget_goal_period_contribution_goal_id")
            .OnDelete(DeleteBehavior.Restrict);
    }

    protected override void ConfigureIndexes(EntityTypeBuilder<BudgetGoalPeriodContribution> builder)
    {
        builder.HasIndex(x => new { x.LedgerId, x.BudgetPeriodId, x.BudgetSavingsGoalId })
            .IsUnique()
            .HasDatabaseName("ux_budget_goal_period_contribution_period_goal");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<BudgetGoalPeriodContribution> builder) =>
        builder.Ignore(x => x.DomainEvents);
}