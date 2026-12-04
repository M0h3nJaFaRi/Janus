using Janus.Domain.Models.Core.Aggregate.MarketQuotes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class InflationIndexPointConfiguration : JanusConfiguration<InflationIndexPoint, Guid>
{
    protected override string GetTableName() => "inflation_index_point";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<InflationIndexPoint> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_inflation_index_point");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<InflationIndexPoint> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .HasColumnType("BINARY(16)")
            .HasConversion(
                g => g == null ? null : g.Value.ToByteArray(),
                b => b == null ? null : new Guid(b))
            .HasComment("Optional ledger scope; null is platform series.");

        builder.Property(x => x.EffectiveOn)
            .HasColumnName("effective_on")
            .HasColumnOrder(order.Next())
            .HasColumnType("date")
            .IsRequired();

        builder.Property(x => x.IndexValue)
            .HasColumnName("index_value")
            .HasColumnOrder(order.Next())
            .HasColumnType("DECIMAL(28,8)")
            .IsRequired();

        builder.Property(x => x.Source)
            .HasColumnName("source")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("TINYINT UNSIGNED");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<InflationIndexPoint> builder, ColumnOrder order)
    {
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<InflationIndexPoint> builder)
    {
    }

    protected override void ConfigureIndexes(EntityTypeBuilder<InflationIndexPoint> builder)
    {
        builder.HasIndex(x => new { x.LedgerId, x.EffectiveOn })
            .HasDatabaseName("ix_inflation_index_point_lookup");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<InflationIndexPoint> builder)
    {
        builder.Ignore(x => x.DomainEvents);
    }
}