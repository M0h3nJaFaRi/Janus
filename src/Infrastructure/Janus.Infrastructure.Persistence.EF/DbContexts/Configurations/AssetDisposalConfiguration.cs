using Janus.Domain.Models.Core.Aggregate.Assets.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class AssetDisposalConfiguration : JanusConfiguration<AssetDisposal, Guid>
{
    protected override string GetTableName() => "asset_disposal";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<AssetDisposal> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_asset_disposal");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<AssetDisposal> builder, ColumnOrder order)
    {
        builder.Property(x => x.DisposedOn)
            .HasColumnName("disposed_on")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DATE");

        builder.Property(x => x.Quantity)
            .HasColumnName("quantity")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DECIMAL(28,8)");

        builder.Property(x => x.GrossProceeds)
            .HasColumnName("gross_proceeds")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DECIMAL(28,8)");

        builder.Property(x => x.DisposalFees)
            .HasColumnName("disposal_fees")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DECIMAL(28,8)");

        builder.Property(x => x.CurrencyCode)
            .HasColumnName("currency_code")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasMaxLength(3)
            .HasColumnType("char(3)");

        builder.Property(x => x.TotalRealizedGainLoss)
            .HasColumnName("total_realized_gain_loss")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DECIMAL(28,8)");

        builder.Ignore(x => x.DomainEvents);
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<AssetDisposal> builder, ColumnOrder order)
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

    protected override void ConfigureRelationships(EntityTypeBuilder<AssetDisposal> builder)
    {
        builder.HasMany<AssetDisposalLotAllocation>("_allocations")
            .WithOne()
            .HasForeignKey(x => x.DisposalId)
            .HasConstraintName("fk_asset_disposal_lot_allocation_disposal_id")
            .OnDelete(DeleteBehavior.Cascade);
    }

    protected override void ConfigureIndexes(EntityTypeBuilder<AssetDisposal> builder)
    {
        builder.HasIndex(x => new { x.AssetId, x.DisposedOn })
            .HasDatabaseName("ix_asset_disposal_asset_disposed_on");

        builder.HasIndex(x => new { x.LedgerId, x.DisposedOn })
            .HasDatabaseName("ix_asset_disposal_ledger_disposed_on");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<AssetDisposal> builder)
    {
        builder.Ignore(x => x.Allocations);
    }
}