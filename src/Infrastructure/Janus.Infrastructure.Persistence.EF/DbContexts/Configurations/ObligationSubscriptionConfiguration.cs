using Janus.Domain.Models.Core.Aggregate.Obligations.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class ObligationSubscriptionConfiguration : JanusConfiguration<ObligationSubscription, Guid>
{
    protected override string GetTableName() => "obligation_subscription";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<ObligationSubscription> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_obligation_subscription");

        builder.Property(x => x.Id)
            .HasColumnName("obligation_id")
            .HasColumnOrder(order.Next())
            .HasComment("Shared PK/FK to obligation.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<ObligationSubscription> builder, ColumnOrder order)
    {
        builder.Property(x => x.ProviderName)
            .HasColumnName("provider_name")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasMaxLength(128)
            .HasColumnType("varchar(128)");

        builder.Property(x => x.BillingIntervalDays)
            .HasColumnName("billing_interval_days")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("smallint unsigned");

        builder.Property(x => x.DueOn)
            .HasColumnName("due_on")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DATE");

        builder.Property(x => x.Amount)
            .HasColumnName("amount")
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

    protected override void ConfigureForeignKeys(EntityTypeBuilder<ObligationSubscription> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<ObligationSubscription> builder) { }

    protected override void ConfigureIndexes(EntityTypeBuilder<ObligationSubscription> builder)
    {
        builder.HasIndex(x => x.LedgerId)
            .HasDatabaseName("ix_obligation_subscription_ledger_id");

        builder.HasIndex(x => new { x.LedgerId, x.DueOn })
            .HasDatabaseName("ix_obligation_subscription_ledger_due_on");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<ObligationSubscription> builder)
    {
        builder.Ignore(x => x.ObligationId);
        builder.Ignore(x => x.DomainEvents);
    }
}