using Janus.Domain.Models.Core.Aggregate.Counterparties;
using Janus.Domain.Models.Core.Aggregate.ExpenseShares;
using Janus.Domain.Models.Core.Aggregate.Ledgers;
using Janus.Domain.Models.Core.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class LedgerExpenseSettlementConfiguration : JanusConfiguration<LedgerExpenseSettlement, Guid>
{
    protected override string GetTableName() => "ledger_expense_settlement";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<LedgerExpenseSettlement> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_ledger_expense_settlement");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<LedgerExpenseSettlement> builder, ColumnOrder order)
    {
        builder.ComplexProperty(x => x.Amount, money =>
        {
            money.Property(m => m.Amount).HasColumnName("amount").HasColumnType("decimal(18,4)").IsRequired();
            money.Property(m => m.Currency)
                .HasColumnName("currency_code")
                .HasMaxLength(3)
                .IsRequired()
                .HasConversion(c => c.Value, v => CurrencyCode.Create(v));
        });

        builder.Property(x => x.SettledOn)
            .HasColumnName("settled_on")
            .HasColumnOrder(order.Next())
            .IsRequired();

        builder.Property(x => x.Memo)
            .HasColumnName("memo")
            .HasColumnOrder(order.Next())
            .HasMaxLength(500);
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<LedgerExpenseSettlement> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.FromCounterpartyId)
            .HasColumnName("from_counterparty_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.ToCounterpartyId)
            .HasColumnName("to_counterparty_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<LedgerExpenseSettlement> builder)
    {
        builder.HasOne<Ledger>()
            .WithMany()
            .HasForeignKey(x => x.LedgerId)
            .HasConstraintName("fk_ledger_expense_settlement_ledger_id")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<LedgerCounterparty>()
            .WithMany()
            .HasForeignKey(x => x.FromCounterpartyId)
            .HasConstraintName("fk_ledger_expense_settlement_from_counterparty_id")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<LedgerCounterparty>()
            .WithMany()
            .HasForeignKey(x => x.ToCounterpartyId)
            .HasConstraintName("fk_ledger_expense_settlement_to_counterparty_id")
            .OnDelete(DeleteBehavior.Restrict);
    }

    protected override void ConfigureIndexes(EntityTypeBuilder<LedgerExpenseSettlement> builder)
    {
        builder.HasIndex(x => x.LedgerId).HasDatabaseName("ix_ledger_expense_settlement_ledger_id");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<LedgerExpenseSettlement> builder) =>
        builder.Ignore(x => x.DomainEvents);
}