using Janus.Domain.Models.Core.Aggregate.Assets.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class AssetDepositInterestPlanConfiguration : JanusConfiguration<AssetDepositInterestPlan, Guid>
{
    protected override string GetTableName() => "asset_deposit_interest_plan";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<AssetDepositInterestPlan> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_asset_deposit_interest_plan");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<AssetDepositInterestPlan> builder, ColumnOrder order)
    {
        builder.Property(x => x.AssetId)
            .HasColumnName("asset_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.AnnualNominalRate)
            .HasColumnName("annual_nominal_rate")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DECIMAL(28,8)");

        builder.Property(x => x.AccrualDayOfMonth)
            .HasColumnName("accrual_day_of_month")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("TINYINT UNSIGNED");

        builder.Property(x => x.IncomeAccountId)
            .HasColumnName("income_account_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("bigint unsigned");

        builder.Property(x => x.AccruesFrom)
            .HasColumnName("accrues_from")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DATE");

        builder.Property(x => x.IsActive)
            .HasColumnName("is_active")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BIT(1)");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<AssetDepositInterestPlan> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<AssetDepositInterestPlan> builder) { }

    protected override void ConfigureIndexes(EntityTypeBuilder<AssetDepositInterestPlan> builder)
    {
        builder.HasIndex(x => x.AssetId)
            .IsUnique()
            .HasDatabaseName("ux_asset_deposit_interest_plan_asset_id");

        builder.HasIndex(x => new { x.LedgerId, x.IsActive })
            .HasDatabaseName("ix_asset_deposit_interest_plan_ledger_active");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<AssetDepositInterestPlan> builder) { }
}