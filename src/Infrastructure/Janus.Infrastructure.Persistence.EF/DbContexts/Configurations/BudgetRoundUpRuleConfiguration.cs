using Janus.Domain.Models.Core.Aggregate.BudgetGoals;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class BudgetRoundUpRuleConfiguration : JanusConfiguration<BudgetRoundUpRule, Guid>
{
    protected override string GetTableName() => "budget_round_up_rule";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<BudgetRoundUpRule> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_budget_round_up_rule");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<BudgetRoundUpRule> builder, ColumnOrder order)
    {
        builder.Property(x => x.IsEnabled)
            .HasColumnName("is_enabled")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BIT(1)");

        builder.Property(x => x.RoundUpIncrement)
            .HasColumnName("round_up_increment")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DECIMAL(28,8)");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<BudgetRoundUpRule> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.DestinationGoalId)
            .HasColumnName("destination_goal_id")
            .HasColumnOrder(order.Next())
            .HasColumnType("BINARY(16)")
            .HasConversion(
                g => g.HasValue ? g.Value.ToByteArray() : null,
                b => b == null ? null : new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<BudgetRoundUpRule> builder) { }

    protected override void ConfigureIndexes(EntityTypeBuilder<BudgetRoundUpRule> builder)
    {
        builder.HasIndex(x => x.LedgerId).IsUnique().HasDatabaseName("ux_budget_round_up_rule_ledger_id");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<BudgetRoundUpRule> builder) =>
        builder.Ignore(x => x.DomainEvents);
}