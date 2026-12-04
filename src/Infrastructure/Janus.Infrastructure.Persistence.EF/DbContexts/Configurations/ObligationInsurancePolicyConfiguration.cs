using Janus.Domain.Models.Core.Aggregate.Obligations.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class ObligationInsurancePolicyConfiguration : JanusConfiguration<ObligationInsurancePolicy, Guid>
{
    protected override string GetTableName() => "obligation_insurance_policy";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<ObligationInsurancePolicy> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_obligation_insurance_policy");

        builder.Property(x => x.Id)
            .HasColumnName("obligation_id")
            .HasColumnOrder(order.Next())
            .HasComment("Shared PK/FK to obligation.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<ObligationInsurancePolicy> builder, ColumnOrder order)
    {
        builder.Property(x => x.InsurerName)
            .HasColumnName("insurer_name")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasMaxLength(128)
            .HasColumnType("varchar(128)");

        builder.Property(x => x.PolicyNumber)
            .HasColumnName("policy_number")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasMaxLength(64)
            .HasColumnType("varchar(64)");

        builder.Property(x => x.CoverageEndsOn)
            .HasColumnName("coverage_ends_on")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DATE");

        builder.Property(x => x.PremiumDueOn)
            .HasColumnName("premium_due_on")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DATE");

        builder.Property(x => x.PremiumAmount)
            .HasColumnName("premium_amount")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DECIMAL(28,8)");

        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("TINYINT UNSIGNED");

        builder.Property(x => x.PaidOn)
            .HasColumnName("paid_on")
            .HasColumnOrder(order.Next())
            .HasColumnType("DATE");

        builder.Property(x => x.ClosedOn)
            .HasColumnName("closed_on")
            .HasColumnOrder(order.Next())
            .HasColumnType("DATE");

        builder.Property(x => x.JournalEntryId)
            .HasColumnName("journal_entry_id")
            .HasColumnOrder(order.Next())
            .HasColumnType("BINARY(16)")
            .HasConversion(
                g => g.HasValue ? g.Value.ToByteArray() : null,
                b => b == null ? null : new Guid(b));

        builder.Property(x => x.LedgerTransactionId)
            .HasColumnName("ledger_transaction_id")
            .HasColumnOrder(order.Next())
            .HasColumnType("BINARY(16)")
            .HasConversion(
                g => g.HasValue ? g.Value.ToByteArray() : null,
                b => b == null ? null : new Guid(b));
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<ObligationInsurancePolicy> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<ObligationInsurancePolicy> builder) { }

    protected override void ConfigureIndexes(EntityTypeBuilder<ObligationInsurancePolicy> builder)
    {
        builder.HasIndex(x => x.LedgerId)
            .HasDatabaseName("ix_obligation_insurance_policy_ledger_id");

        builder.HasIndex(x => new { x.LedgerId, x.PremiumDueOn })
            .HasDatabaseName("ix_obligation_insurance_policy_ledger_premium_due_on");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<ObligationInsurancePolicy> builder)
    {
        builder.Ignore(x => x.ObligationId);
        builder.Ignore(x => x.DomainEvents);
    }
}