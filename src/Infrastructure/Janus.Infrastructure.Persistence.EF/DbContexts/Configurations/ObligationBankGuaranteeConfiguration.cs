using Janus.Domain.Models.Core.Aggregate.Obligations.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class ObligationBankGuaranteeConfiguration : JanusConfiguration<ObligationBankGuarantee, Guid>
{
    protected override string GetTableName() => "obligation_bank_guarantee";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<ObligationBankGuarantee> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_obligation_bank_guarantee");

        builder.Property(x => x.Id)
            .HasColumnName("obligation_id")
            .HasColumnOrder(order.Next())
            .HasComment("Shared PK/FK to obligation.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<ObligationBankGuarantee> builder, ColumnOrder order)
    {
        builder.Property(x => x.Amount)
            .HasColumnName("amount")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DECIMAL(28,8)");

        builder.Property(x => x.BeneficiaryName)
            .HasColumnName("beneficiary_name")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasMaxLength(128)
            .HasColumnType("varchar(128)");

        builder.Property(x => x.IssuingBankName)
            .HasColumnName("issuing_bank_name")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasMaxLength(128)
            .HasColumnType("varchar(128)");

        builder.Property(x => x.ExpiresOn)
            .HasColumnName("expires_on")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DATE");

        builder.Property(x => x.CollateralMemo)
            .HasColumnName("collateral_memo")
            .HasColumnOrder(order.Next())
            .HasMaxLength(512)
            .HasColumnType("varchar(512)");

        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("TINYINT UNSIGNED");

        builder.Property(x => x.ClosedOn)
            .HasColumnName("closed_on")
            .HasColumnOrder(order.Next())
            .HasColumnType("DATE");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<ObligationBankGuarantee> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<ObligationBankGuarantee> builder) { }

    protected override void ConfigureIndexes(EntityTypeBuilder<ObligationBankGuarantee> builder)
    {
        builder.HasIndex(x => x.LedgerId)
            .HasDatabaseName("ix_obligation_bank_guarantee_ledger_id");

        builder.HasIndex(x => new { x.LedgerId, x.ExpiresOn })
            .HasDatabaseName("ix_obligation_bank_guarantee_ledger_expires_on");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<ObligationBankGuarantee> builder)
    {
        builder.Ignore(x => x.ObligationId);
        builder.Ignore(x => x.DomainEvents);
    }
}