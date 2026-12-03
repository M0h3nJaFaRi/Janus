using Janus.Domain.Models.Core.Aggregate.BudgetGoals;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class BudgetGoalTemplateConfiguration : JanusConfiguration<BudgetGoalTemplate, Guid>
{
    protected override string GetTableName() => "budget_goal_template";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<BudgetGoalTemplate> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_budget_goal_template");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<BudgetGoalTemplate> builder, ColumnOrder order)
    {
        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasMaxLength(128)
            .HasColumnType("varchar(128)");

        builder.Property(x => x.Kind)
            .HasColumnName("kind")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("TINYINT UNSIGNED");

        builder.Property(x => x.DefaultTargetAmount)
            .HasColumnName("default_target_amount")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DECIMAL(28,8)");

        builder.Property(x => x.DefaultPriority)
            .HasColumnName("default_priority")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("INT");

        builder.Property(x => x.SortOrder)
            .HasColumnName("sort_order")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("INT");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<BudgetGoalTemplate> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<BudgetGoalTemplate> builder) { }

    protected override void ConfigureIndexes(EntityTypeBuilder<BudgetGoalTemplate> builder)
    {
        builder.HasIndex(x => x.LedgerId).HasDatabaseName("ix_budget_goal_template_ledger_id");
        builder.HasIndex(x => new { x.LedgerId, x.Name }).IsUnique().HasDatabaseName("ux_budget_goal_template_ledger_name");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<BudgetGoalTemplate> builder) =>
        builder.Ignore(x => x.DomainEvents);
}