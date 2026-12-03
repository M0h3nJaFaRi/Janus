using Janus.Domain.Models.Core.Aggregate.BudgetGoals;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class BudgetSavingsGoalConfiguration : JanusConfiguration<BudgetSavingsGoal, Guid>
{
    protected override string GetTableName() => "budget_savings_goal";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<BudgetSavingsGoal> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_budget_savings_goal");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<BudgetSavingsGoal> builder, ColumnOrder order)
    {
        builder.Property(x => x.Kind)
            .HasColumnName("kind")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("TINYINT UNSIGNED")
            .HasComment("Goal kind (ref: BudgetSavingsGoalKind).");

        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasMaxLength(128)
            .HasColumnType("varchar(128)");

        builder.Property(x => x.TargetAmount)
            .HasColumnName("target_amount")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DECIMAL(28,8)");

        builder.Property(x => x.SavedAmount)
            .HasColumnName("saved_amount")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DECIMAL(28,8)");

        builder.Property(x => x.CurrencyCode)
            .HasColumnName("currency_code")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasMaxLength(3)
            .HasColumnType("char(3)");

        builder.Property(x => x.TargetDate)
            .HasColumnName("target_date")
            .HasColumnOrder(order.Next())
            .HasColumnType("DATE");

        builder.Property(x => x.Priority)
            .HasColumnName("priority")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("INT");

        builder.Property(x => x.SortOrder)
            .HasColumnName("sort_order")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("INT");

        builder.Property(x => x.MonthlyContributionCap)
            .HasColumnName("monthly_contribution_cap")
            .HasColumnOrder(order.Next())
            .HasColumnType("DECIMAL(28,8)");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<BudgetSavingsGoal> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.GoalTemplateId)
            .HasColumnName("goal_template_id")
            .HasColumnOrder(order.Next())
            .HasColumnType("BINARY(16)")
            .HasConversion(
                g => g.HasValue ? g.Value.ToByteArray() : null,
                b => b == null ? null : new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<BudgetSavingsGoal> builder) { }

    protected override void ConfigureIndexes(EntityTypeBuilder<BudgetSavingsGoal> builder)
    {
        builder.HasIndex(x => x.LedgerId).HasDatabaseName("ix_budget_savings_goal_ledger_id");
        builder.HasIndex(x => new { x.LedgerId, x.Name }).IsUnique().HasDatabaseName("ux_budget_savings_goal_ledger_name");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<BudgetSavingsGoal> builder) =>
        builder.Ignore(x => x.DomainEvents);
}