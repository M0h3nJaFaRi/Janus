using Janus.Domain.Models.Core.Aggregate.Assets.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class AssetDepreciationScheduleConfiguration : JanusConfiguration<AssetDepreciationSchedule, Guid>
{
    protected override string GetTableName() => "asset_depreciation_schedule";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<AssetDepreciationSchedule> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_asset_depreciation_schedule");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<AssetDepreciationSchedule> builder, ColumnOrder order)
    {
        builder.Property(x => x.AssetId)
            .HasColumnName("asset_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.Method)
            .HasColumnName("method")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("TINYINT UNSIGNED");

        builder.Property(x => x.DepreciableBasis)
            .HasColumnName("depreciable_basis")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DECIMAL(28,8)");

        builder.Property(x => x.SalvageValue)
            .HasColumnName("salvage_value")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DECIMAL(28,8)");

        builder.Property(x => x.LifeMonths)
            .HasColumnName("life_months")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("INT");

        builder.Property(x => x.DecliningBalanceMultiplier)
            .HasColumnName("declining_balance_multiplier")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DECIMAL(28,8)");

        builder.Property(x => x.StartOn)
            .HasColumnName("start_on")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DATE");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<AssetDepreciationSchedule> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<AssetDepreciationSchedule> builder)
    {
        builder.HasMany<AssetDepreciationPeriod>("_periods")
            .WithOne()
            .HasForeignKey(x => x.ScheduleId)
            .HasConstraintName("fk_asset_depreciation_period_schedule_id")
            .OnDelete(DeleteBehavior.Cascade);
    }

    protected override void ConfigureIndexes(EntityTypeBuilder<AssetDepreciationSchedule> builder)
    {
        builder.HasIndex(x => x.AssetId)
            .IsUnique()
            .HasDatabaseName("ux_asset_depreciation_schedule_asset_id");

        builder.HasIndex(x => x.LedgerId)
            .HasDatabaseName("ix_asset_depreciation_schedule_ledger_id");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<AssetDepreciationSchedule> builder)
    {
        builder.Ignore(x => x.Periods);
    }
}