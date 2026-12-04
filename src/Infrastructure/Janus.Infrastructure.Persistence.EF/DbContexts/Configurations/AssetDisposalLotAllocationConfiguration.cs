using Janus.Domain.Models.Core.Aggregate.Assets.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class AssetDisposalLotAllocationConfiguration : JanusConfiguration<AssetDisposalLotAllocation, Guid>
{
    protected override string GetTableName() => "asset_disposal_lot_allocation";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<AssetDisposalLotAllocation> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_asset_disposal_lot_allocation");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<AssetDisposalLotAllocation> builder, ColumnOrder order)
    {
        builder.Property(x => x.Quantity)
            .HasColumnName("quantity")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DECIMAL(28,8)");

        builder.Property(x => x.AllocatedCostBasis)
            .HasColumnName("allocated_cost_basis")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DECIMAL(28,8)");

        builder.Property(x => x.AllocatedProceeds)
            .HasColumnName("allocated_proceeds")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DECIMAL(28,8)");

        builder.Property(x => x.RealizedGainLoss)
            .HasColumnName("realized_gain_loss")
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

    protected override void ConfigureForeignKeys(EntityTypeBuilder<AssetDisposalLotAllocation> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.DisposalId)
            .HasColumnName("disposal_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.LotId)
            .HasColumnName("lot_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<AssetDisposalLotAllocation> builder) { }

    protected override void ConfigureIndexes(EntityTypeBuilder<AssetDisposalLotAllocation> builder)
    {
        builder.HasIndex(x => new { x.DisposalId, x.LotId })
            .IsUnique()
            .HasDatabaseName("ux_asset_disposal_lot_allocation_disposal_lot");

        builder.HasIndex(x => x.LotId)
            .HasDatabaseName("ix_asset_disposal_lot_allocation_lot_id");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<AssetDisposalLotAllocation> builder) { }
}