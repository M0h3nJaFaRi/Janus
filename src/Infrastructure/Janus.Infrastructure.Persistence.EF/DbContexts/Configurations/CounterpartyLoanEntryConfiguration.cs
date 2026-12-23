using Janus.Domain.Models.Core.Aggregate.Counterparties;
using Janus.Domain.Models.Core.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class CounterpartyLoanEntryConfiguration : JanusConfiguration<CounterpartyLoanEntry, Guid>
{
    protected override string GetTableName() => "counterparty_loan_entry";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<CounterpartyLoanEntry> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_counterparty_loan_entry");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<CounterpartyLoanEntry> builder, ColumnOrder order)
    {
        builder.Property(x => x.CounterpartyId)
            .HasColumnName("counterparty_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.Kind)
            .HasColumnName("kind")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("TINYINT UNSIGNED");

        builder.ComplexProperty(x => x.Amount, money =>
        {
            money.Property(m => m.Amount)
                .HasColumnName("amount")
                .HasColumnType("decimal(18,4)")
                .IsRequired();

            money.Property(m => m.Currency)
                .HasColumnName("currency_code")
                .HasMaxLength(3)
                .IsRequired()
                .HasConversion(c => c.Value, v => CurrencyCode.Create(v));
        });

        builder.Property(x => x.OccurredOn)
            .HasColumnName("occurred_on")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("date");

        builder.Property(x => x.Memo)
            .HasColumnName("memo")
            .HasColumnOrder(order.Next())
            .HasMaxLength(512)
            .HasColumnType("varchar(512)");

        builder.Property(x => x.LedgerTransactionId)
            .HasColumnName("ledger_transaction_id")
            .HasColumnOrder(order.Next())
            .HasColumnType("BINARY(16)")
            .HasConversion(
                g => g.HasValue ? g.Value.ToByteArray() : null!,
                b => b == null ? null : new Guid(b));
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<CounterpartyLoanEntry> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<CounterpartyLoanEntry> builder)
    {
        builder.HasOne<LedgerCounterparty>()
            .WithMany()
            .HasForeignKey(x => x.CounterpartyId)
            .HasConstraintName("fk_counterparty_loan_entry_counterparty_id")
            .OnDelete(DeleteBehavior.Restrict);
    }

    protected override void ConfigureIndexes(EntityTypeBuilder<CounterpartyLoanEntry> builder)
    {
        builder.HasIndex(x => new { x.LedgerId, x.CounterpartyId })
            .HasDatabaseName("ix_counterparty_loan_entry_ledger_counterparty");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<CounterpartyLoanEntry> builder) =>
        builder.Ignore(x => x.DomainEvents);
}