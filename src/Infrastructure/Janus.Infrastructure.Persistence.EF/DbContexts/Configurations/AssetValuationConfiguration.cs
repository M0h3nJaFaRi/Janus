using Janus.Domain.Models.Core.Aggregate.Assets.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class AssetValuationConfiguration : JanusConfiguration<AssetValuation, Guid>
{
    protected override string GetTableName() => "asset_valuation";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<AssetValuation> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_asset_valuation");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<AssetValuation> builder, ColumnOrder order)
    {
        builder.Property(x => x.EffectiveOn)
            .HasColumnName("effective_on")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DATE");

        builder.Property(x => x.MarketValue)
            .HasColumnName("market_value")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DECIMAL(28,8)");

        builder.Property(x => x.CurrencyCode)
            .HasColumnName("currency_code")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasMaxLength(3)
            .HasColumnType("char(3)");

        builder.Property(x => x.Source)
            .HasColumnName("source")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("TINYINT UNSIGNED")
            .HasComment("Valuation source (ref: AssetValuationSource).");

        builder.Property(x => x.Memo)
            .HasColumnName("memo")
            .HasColumnOrder(order.Next())
            .HasMaxLength(512)
            .HasColumnType("varchar(512)");

        builder.Ignore(x => x.DomainEvents);
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<AssetValuation> builder, ColumnOrder order)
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

    protected override void ConfigureRelationships(EntityTypeBuilder<AssetValuation> builder) { }

    protected override void ConfigureIndexes(EntityTypeBuilder<AssetValuation> builder)
    {
        builder.HasIndex(x => new { x.AssetId, x.EffectiveOn, x.CreatedAt })
            .HasDatabaseName("ix_asset_valuation_asset_effective_created");

        builder.HasIndex(x => new { x.LedgerId, x.AssetId, x.EffectiveOn })
            .HasDatabaseName("ix_asset_valuation_ledger_asset_effective");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<AssetValuation> builder) { }
}