using Janus.Domain.Models.Core.Aggregate.Assets;
using Janus.Domain.Models.Core.Aggregate.Assets.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class AssetConfiguration : JanusConfiguration<Asset, Guid>
{
    protected override string GetTableName() => "asset";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<Asset> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_asset");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<Asset> builder, ColumnOrder order)
    {
        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasMaxLength(256)
            .HasColumnType("varchar(256)");

        builder.Property(x => x.Memo)
            .HasColumnName("memo")
            .HasColumnOrder(order.Next())
            .HasMaxLength(512)
            .HasColumnType("varchar(512)");

        builder.Property(x => x.Kind)
            .HasColumnName("kind")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("TINYINT UNSIGNED")
            .HasComment("Asset kind (ref: AssetKind).");

        builder.Property(x => x.AssetAccountId)
            .HasColumnName("asset_account_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("bigint unsigned");

        builder.Property(x => x.CurrencyCode)
            .HasColumnName("currency_code")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasMaxLength(3)
            .HasColumnType("char(3)");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<Asset> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasComment("Owning ledger.")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<Asset> builder)
    {
        builder.HasMany<AssetLot>("_lots")
            .WithOne()
            .HasForeignKey(x => x.AssetId)
            .HasConstraintName("fk_asset_lot_asset_id")
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany<AssetValuation>("_valuations")
            .WithOne()
            .HasForeignKey(x => x.AssetId)
            .HasConstraintName("fk_asset_valuation_asset_id")
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany<AssetDisposal>("_disposals")
            .WithOne()
            .HasForeignKey(x => x.AssetId)
            .HasConstraintName("fk_asset_disposal_asset_id")
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<AssetDepreciationSchedule>("_depreciationSchedule")
            .WithOne()
            .HasForeignKey<AssetDepreciationSchedule>(x => x.AssetId)
            .HasConstraintName("fk_asset_depreciation_schedule_asset_id")
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<AssetDepositInterestPlan>("_depositInterestPlan")
            .WithOne()
            .HasForeignKey<AssetDepositInterestPlan>(x => x.AssetId)
            .HasConstraintName("fk_asset_deposit_interest_plan_asset_id")
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<AssetPreciousMetalProfile>("_preciousMetalProfile")
            .WithOne()
            .HasForeignKey<AssetPreciousMetalProfile>(x => x.AssetId)
            .HasConstraintName("fk_asset_precious_metal_profile_asset_id")
            .OnDelete(DeleteBehavior.Cascade);
    }

    protected override void ConfigureIndexes(EntityTypeBuilder<Asset> builder)
    {
        builder.HasIndex(x => x.LedgerId)
            .HasDatabaseName("ix_asset_ledger_id");

        builder.HasIndex(x => new { x.LedgerId, x.Name })
            .HasDatabaseName("ix_asset_ledger_name");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<Asset> builder)
    {
        builder.Ignore(x => x.Lots);
        builder.Ignore(x => x.Valuations);
        builder.Ignore(x => x.Disposals);
        builder.Ignore(x => x.DepreciationSchedule);
        builder.Ignore(x => x.DepositInterestPlan);
        builder.Ignore(x => x.PreciousMetalProfile);
        builder.Ignore(x => x.DomainEvents);
    }
}