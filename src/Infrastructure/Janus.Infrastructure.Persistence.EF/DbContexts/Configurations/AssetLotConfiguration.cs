using Janus.Domain.Models.Core.Aggregate.Assets.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class AssetLotConfiguration : JanusConfiguration<AssetLot, Guid>
{
    protected override string GetTableName() => "asset_lot";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<AssetLot> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_asset_lot");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<AssetLot> builder, ColumnOrder order)
    {
        builder.Property(x => x.SequenceNumber)
            .HasColumnName("sequence_number")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("INT");

        builder.Property(x => x.Quantity)
            .HasColumnName("quantity")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DECIMAL(28,8)");

        builder.Property(x => x.RemainingQuantity)
            .HasColumnName("remaining_quantity")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DECIMAL(28,8)");

        builder.Property(x => x.UnitCost)
            .HasColumnName("unit_cost")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DECIMAL(28,8)");

        builder.Property(x => x.AcquisitionFees)
            .HasColumnName("acquisition_fees")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DECIMAL(28,8)");

        builder.Property(x => x.CurrencyCode)
            .HasColumnName("currency_code")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasMaxLength(3)
            .HasColumnType("char(3)");

        builder.Property(x => x.AcquiredOn)
            .HasColumnName("acquired_on")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DATE");

        builder.Ignore(x => x.DomainEvents);
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<AssetLot> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.AssetId)
            .HasColumnName("asset_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<AssetLot> builder) { }

    protected override void ConfigureIndexes(EntityTypeBuilder<AssetLot> builder)
    {
        builder.HasIndex(x => new { x.AssetId, x.SequenceNumber })
            .IsUnique()
            .HasDatabaseName("ux_asset_lot_asset_sequence");

        builder.HasIndex(x => new { x.LedgerId, x.AcquiredOn })
            .HasDatabaseName("ix_asset_lot_ledger_acquired_on");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<AssetLot> builder) { }
}