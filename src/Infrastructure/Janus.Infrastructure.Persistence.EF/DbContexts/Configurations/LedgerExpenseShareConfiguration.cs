using Janus.Domain.Models.Core.Aggregate.Counterparties;
using Janus.Domain.Models.Core.Aggregate.ExpenseShares;
using Janus.Domain.Models.Core.Aggregate.ExpenseShares.Entities;
using Janus.Domain.Models.Core.Aggregate.Ledgers;
using Janus.Domain.Models.Core.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class LedgerExpenseShareConfiguration : JanusConfiguration<LedgerExpenseShare, Guid>
{
    protected override string GetTableName() => "ledger_expense_share";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<LedgerExpenseShare> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_ledger_expense_share");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<LedgerExpenseShare> builder, ColumnOrder order)
    {
        builder.Property(x => x.Title)
            .HasColumnName("title")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasMaxLength(200);

        builder.ComplexProperty(x => x.TotalAmount, money =>
        {
            money.Property(m => m.Amount).HasColumnName("total_amount").HasColumnType("decimal(18,4)").IsRequired();
            money.Property(m => m.Currency)
                .HasColumnName("currency_code")
                .HasMaxLength(3)
                .IsRequired()
                .HasConversion(c => c.Value, v => CurrencyCode.Create(v));
        });

        builder.Property(x => x.ExpenseOn)
            .HasColumnName("expense_on")
            .HasColumnOrder(order.Next())
            .IsRequired();

        builder.Property(x => x.IsSettled)
            .HasColumnName("is_settled")
            .HasColumnOrder(order.Next())
            .IsRequired();
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<LedgerExpenseShare> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.PaidByCounterpartyId)
            .HasColumnName("paid_by_counterparty_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<LedgerExpenseShare> builder)
    {
        builder.HasOne<Ledger>()
            .WithMany()
            .HasForeignKey(x => x.LedgerId)
            .HasConstraintName("fk_ledger_expense_share_ledger_id")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<LedgerCounterparty>()
            .WithMany()
            .HasForeignKey(x => x.PaidByCounterpartyId)
            .HasConstraintName("fk_ledger_expense_share_paid_by_counterparty_id")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany<ExpenseShareParticipant>("_participants")
            .WithOne()
            .HasForeignKey(x => x.ExpenseShareId)
            .HasConstraintName("fk_expense_share_participant_expense_share_id")
            .OnDelete(DeleteBehavior.Cascade);

    }

    protected override void ConfigureIndexes(EntityTypeBuilder<LedgerExpenseShare> builder)
    {
        builder.HasIndex(x => x.LedgerId).HasDatabaseName("ix_ledger_expense_share_ledger_id");
        builder.HasIndex(x => new { x.LedgerId, x.IsSettled }).HasDatabaseName("ix_ledger_expense_share_ledger_settled");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<LedgerExpenseShare> builder)
    {
        builder.Ignore(x => x.DomainEvents);
        builder.Ignore(x => x.Participants);
    }
}