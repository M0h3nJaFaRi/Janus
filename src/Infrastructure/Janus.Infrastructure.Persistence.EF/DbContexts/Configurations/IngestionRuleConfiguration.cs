using Janus.Domain.Models.Core.Aggregate.Ingestion;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class IngestionRuleConfiguration : JanusConfiguration<IngestionRule, Guid>
{
    protected override string GetTableName() => "ingestion_rule";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<IngestionRule> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_ingestion_rule");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<IngestionRule> builder, ColumnOrder order)
    {
        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasMaxLength(128)
            .HasColumnType("varchar(128)");

        builder.Property(x => x.IsEnabled)
            .HasColumnName("is_enabled")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("tinyint(1)");

        builder.Property(x => x.SortOrder)
            .HasColumnName("sort_order")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("smallint unsigned");

        builder.Property(x => x.StopProcessing)
            .HasColumnName("stop_processing")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("tinyint(1)");

        builder.Property(x => x.DefinitionJson)
            .HasColumnName("definition_json")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("json");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<IngestionRule> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<IngestionRule> builder) { }

    protected override void ConfigureIndexes(EntityTypeBuilder<IngestionRule> builder)
    {
        builder.HasIndex(x => new { x.LedgerId, x.SortOrder, x.Id })
            .HasDatabaseName("ix_ingestion_rule_ledger_sort");

        builder.HasIndex(x => new { x.LedgerId, x.Name })
            .IsUnique()
            .HasDatabaseName("ux_ingestion_rule_ledger_name");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<IngestionRule> builder)
    {
        builder.Ignore(x => x.DomainEvents);
    }
}