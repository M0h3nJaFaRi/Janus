using Janus.Domain.Models.Core.Aggregate.BudgetEnvelopes;
using Janus.Domain.Models.Core.Aggregate.BudgetPeriods;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class BudgetEnvelopeFundingConfiguration : JanusConfiguration<BudgetEnvelopeFunding, Guid>
{
    protected override string GetTableName() => "budget_envelope_funding";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<BudgetEnvelopeFunding> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_budget_envelope_funding");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<BudgetEnvelopeFunding> builder, ColumnOrder order)
    {
        builder.Property(x => x.AssignedAmount)
            .HasColumnName("assigned_amount")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DECIMAL(28,8)")
            .HasComment("Cash assigned to envelope for the period.");

        builder.Property(x => x.CurrencyCode)
            .HasColumnName("currency_code")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasMaxLength(3)
            .HasColumnType("char(3)")
            .HasComment("ISO 4217 for assigned amount.");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<BudgetEnvelopeFunding> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasComment("Owning ledger.")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.BudgetPeriodId)
            .HasColumnName("budget_period_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasComment("Budget period.")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.BudgetEnvelopeId)
            .HasColumnName("budget_envelope_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasComment("Envelope.")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<BudgetEnvelopeFunding> builder)
    {
        builder.HasOne<BudgetPeriod>()
            .WithMany()
            .HasForeignKey(x => x.BudgetPeriodId)
            .HasConstraintName("fk_budget_envelope_funding_budget_period_id")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<BudgetEnvelope>()
            .WithMany()
            .HasForeignKey(x => x.BudgetEnvelopeId)
            .HasConstraintName("fk_budget_envelope_funding_budget_envelope_id")
            .OnDelete(DeleteBehavior.Restrict);
    }

    protected override void ConfigureIndexes(EntityTypeBuilder<BudgetEnvelopeFunding> builder)
    {
        builder.HasIndex(x => new { x.LedgerId, x.BudgetPeriodId, x.BudgetEnvelopeId })
            .IsUnique()
            .HasDatabaseName("ux_budget_envelope_funding_period_envelope");

        builder.HasIndex(x => x.BudgetPeriodId)
            .HasDatabaseName("ix_budget_envelope_funding_budget_period_id");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<BudgetEnvelopeFunding> builder) =>
        builder.Ignore(x => x.DomainEvents);
}