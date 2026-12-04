using Janus.Domain.Models.Core.Aggregate.Assets.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class AssetDepositInterestAccrualConfiguration : JanusConfiguration<AssetDepositInterestAccrual, Guid>
{
    protected override string GetTableName() => "asset_deposit_interest_accrual";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<AssetDepositInterestAccrual> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_asset_deposit_interest_accrual");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<AssetDepositInterestAccrual> builder, ColumnOrder order)
    {
        builder.Property(x => x.AssetId)
            .HasColumnName("asset_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.PeriodStartOn)
            .HasColumnName("period_start_on")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DATE");

        builder.Property(x => x.PeriodEndOn)
            .HasColumnName("period_end_on")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DATE");

        builder.Property(x => x.PrincipalBasis)
            .HasColumnName("principal_basis")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DECIMAL(28,8)");

        builder.Property(x => x.InterestAmount)
            .HasColumnName("interest_amount")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DECIMAL(28,8)");

        builder.Property(x => x.CurrencyCode)
            .HasColumnName("currency_code")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasMaxLength(3)
            .HasColumnType("char(3)");

        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("TINYINT UNSIGNED");

        builder.Property(x => x.LedgerTransactionId)
            .HasColumnName("ledger_transaction_id")
            .HasColumnOrder(order.Next())
            .HasColumnType("BINARY(16)")
            .HasConversion(
                g => g.HasValue ? g.Value.ToByteArray() : null,
                b => b == null ? null : new Guid(b));
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<AssetDepositInterestAccrual> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<AssetDepositInterestAccrual> builder) { }

    protected override void ConfigureIndexes(EntityTypeBuilder<AssetDepositInterestAccrual> builder)
    {
        builder.HasIndex(x => new { x.AssetId, x.PeriodEndOn })
            .IsUnique()
            .HasDatabaseName("ux_asset_deposit_interest_accrual_asset_period_end");

        builder.HasIndex(x => new { x.Status, x.PeriodEndOn })
            .HasDatabaseName("ix_asset_deposit_interest_accrual_status_period_end");

        builder.HasIndex(x => x.LedgerId)
            .HasDatabaseName("ix_asset_deposit_interest_accrual_ledger_id");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<AssetDepositInterestAccrual> builder)
    {
        builder.Ignore(x => x.DomainEvents);
    }
}