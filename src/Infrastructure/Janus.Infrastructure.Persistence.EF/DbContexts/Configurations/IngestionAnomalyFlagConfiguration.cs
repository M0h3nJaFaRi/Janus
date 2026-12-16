using Janus.Domain.Models.Core.Aggregate.Ingestion;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class IngestionAnomalyFlagConfiguration : JanusConfiguration<IngestionAnomalyFlag, Guid>
{
    protected override string GetTableName() => "ingestion_anomaly_flag";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<IngestionAnomalyFlag> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_ingestion_anomaly_flag");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<IngestionAnomalyFlag> builder, ColumnOrder order)
    {
        builder.Property(x => x.Kind)
            .HasColumnName("kind")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("TINYINT UNSIGNED")
            .HasComment("Anomaly kind (ref: AnomalyFlagKind).");

        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("TINYINT UNSIGNED")
            .HasComment("Flag status (ref: AnomalyFlagStatus).");

        builder.Property(x => x.TargetTransactionId)
            .HasColumnName("target_transaction_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.RelatedTransactionId)
            .HasColumnName("related_transaction_id")
            .HasColumnOrder(order.Next())
            .HasColumnType("BINARY(16)")
            .HasConversion(
                g => g.HasValue ? g.Value.ToByteArray() : null,
                b => b == null ? null : new Guid(b));

        builder.Property(x => x.CategoryId)
            .HasColumnName("category_id")
            .HasColumnOrder(order.Next())
            .HasColumnType("BINARY(16)")
            .HasConversion(
                g => g.HasValue ? g.Value.ToByteArray() : null,
                b => b == null ? null : new Guid(b));

        builder.Property(x => x.ReasonJson)
            .HasColumnName("reason_json")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("json");

        builder.Property(x => x.DetectedAtUtc)
            .HasColumnName("detected_at_utc")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("datetime(6)");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<IngestionAnomalyFlag> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasComment("Owning ledger.")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<IngestionAnomalyFlag> builder) { }

    protected override void ConfigureIndexes(EntityTypeBuilder<IngestionAnomalyFlag> builder)
    {
        builder.HasIndex(x => new { x.LedgerId, x.Status, x.DetectedAtUtc })
            .HasDatabaseName("ix_ingestion_anomaly_flag_ledger_status_detected");

        builder.HasIndex(x => new { x.LedgerId, x.TargetTransactionId, x.Kind, x.Status })
            .HasDatabaseName("ix_ingestion_anomaly_flag_ledger_target_kind_status");

        builder.HasIndex(x => new { x.LedgerId, x.TargetTransactionId, x.RelatedTransactionId, x.Kind, x.Status })
            .HasDatabaseName("ix_ingestion_anomaly_flag_ledger_duplicate_lookup");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<IngestionAnomalyFlag> builder)
    {
        builder.Ignore(x => x.DomainEvents);
    }
}