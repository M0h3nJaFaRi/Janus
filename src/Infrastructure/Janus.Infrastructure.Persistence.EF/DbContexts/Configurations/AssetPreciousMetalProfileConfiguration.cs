using Janus.Domain.Models.Core.Aggregate.Assets.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class AssetPreciousMetalProfileConfiguration : JanusConfiguration<AssetPreciousMetalProfile, Guid>
{
    protected override string GetTableName() => "asset_precious_metal_profile";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<AssetPreciousMetalProfile> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_asset_precious_metal_profile");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<AssetPreciousMetalProfile> builder, ColumnOrder order)
    {
        builder.Property(x => x.AssetId)
            .HasColumnName("asset_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.WeightGrams)
            .HasColumnName("weight_grams")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DECIMAL(28,8)");

        builder.Property(x => x.PurityKarat)
            .HasColumnName("purity_karat")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DECIMAL(28,8)")
            .HasComment("Karat scale (0,24]; fine weight uses karat/24.");

        builder.Property(x => x.MakingChargeAmount)
            .HasColumnName("making_charge_amount")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DECIMAL(28,8)")
            .HasComment("Ojrat capitalized into cost.");

        builder.Property(x => x.TaxAmount)
            .HasColumnName("tax_amount")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DECIMAL(28,8)");

        builder.Property(x => x.CoinDenomination)
            .HasColumnName("coin_denomination")
            .HasColumnOrder(order.Next())
            .HasMaxLength(64)
            .HasColumnType("varchar(64)");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<AssetPreciousMetalProfile> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<AssetPreciousMetalProfile> builder)
    {
    }

    protected override void ConfigureIndexes(EntityTypeBuilder<AssetPreciousMetalProfile> builder)
    {
        builder.HasIndex(x => x.AssetId)
            .IsUnique()
            .HasDatabaseName("ux_asset_precious_metal_profile_asset_id");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<AssetPreciousMetalProfile> builder)
    {
    }
}