using Janus.Domain.Models.Core.Aggregate.Assets.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class AssetDepreciationPeriodConfiguration : JanusConfiguration<AssetDepreciationPeriod, Guid>
{
    protected override string GetTableName() => "asset_depreciation_period";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<AssetDepreciationPeriod> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_asset_depreciation_period");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<AssetDepreciationPeriod> builder, ColumnOrder order)
    {
        builder.Property(x => x.ScheduleId)
            .HasColumnName("schedule_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.PeriodIndex)
            .HasColumnName("period_index")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("INT");

        builder.Property(x => x.PeriodEndOn)
            .HasColumnName("period_end_on")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DATE");

        builder.Property(x => x.OpeningBookValue)
            .HasColumnName("opening_book_value")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DECIMAL(28,8)");

        builder.Property(x => x.DepreciationAmount)
            .HasColumnName("depreciation_amount")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DECIMAL(28,8)");

        builder.Property(x => x.ClosingBookValue)
            .HasColumnName("closing_book_value")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DECIMAL(28,8)");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<AssetDepreciationPeriod> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<AssetDepreciationPeriod> builder) { }

    protected override void ConfigureIndexes(EntityTypeBuilder<AssetDepreciationPeriod> builder)
    {
        builder.HasIndex(x => new { x.ScheduleId, x.PeriodIndex })
            .IsUnique()
            .HasDatabaseName("ux_asset_depreciation_period_schedule_index");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<AssetDepreciationPeriod> builder) { }
}