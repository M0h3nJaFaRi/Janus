using Janus.Domain.Models.Core.Aggregate.Ingestion;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class IngestionRuleExecutionConfiguration : JanusConfiguration<IngestionRuleExecution, Guid>
{
    protected override string GetTableName() => "ingestion_rule_execution";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<IngestionRuleExecution> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_ingestion_rule_execution");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<IngestionRuleExecution> builder, ColumnOrder order)
    {
        builder.Property(x => x.RuleId)
            .HasColumnName("rule_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.TargetKind)
            .HasColumnName("target_kind")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("TINYINT UNSIGNED");

        builder.Property(x => x.TargetId)
            .HasColumnName("target_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.AppliedAtUtc)
            .HasColumnName("applied_at_utc")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("datetime(6)");

        builder.Property(x => x.DryRun)
            .HasColumnName("dry_run")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("tinyint(1)");

        builder.Property(x => x.OutcomeJson)
            .HasColumnName("outcome_json")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("json");

        builder.Property(x => x.CorrelationId)
            .HasColumnName("correlation_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasMaxLength(64)
            .HasColumnType("varchar(64)");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<IngestionRuleExecution> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<IngestionRuleExecution> builder) { }

    protected override void ConfigureIndexes(EntityTypeBuilder<IngestionRuleExecution> builder)
    {
        builder.HasIndex(x => new { x.LedgerId, x.AppliedAtUtc })
            .HasDatabaseName("ix_ingestion_rule_execution_ledger_applied");

        builder.HasIndex(x => new { x.RuleId, x.TargetId })
            .HasDatabaseName("ix_ingestion_rule_execution_rule_target");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<IngestionRuleExecution> builder) { }
}