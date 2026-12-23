using Janus.Domain.Models.Core.Aggregate.Counterparties;
using Janus.Domain.Models.Core.Aggregate.ExpenseShares.Entities;
using Janus.Domain.Models.Core.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class ExpenseShareParticipantConfiguration : JanusConfiguration<ExpenseShareParticipant, Guid>
{
    protected override string GetTableName() => "expense_share_participant";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<ExpenseShareParticipant> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_expense_share_participant");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<ExpenseShareParticipant> builder, ColumnOrder order)
    {
        builder.Property(x => x.ShareNumerator)
            .HasColumnName("share_numerator")
            .HasColumnOrder(order.Next())
            .IsRequired();

        builder.Property(x => x.ShareDenominator)
            .HasColumnName("share_denominator")
            .HasColumnOrder(order.Next())
            .IsRequired();

        builder.ComplexProperty(x => x.OwedAmount, money =>
        {
            money.Property(m => m.Amount).HasColumnName("owed_amount").HasColumnType("decimal(18,4)").IsRequired();
            money.Property(m => m.Currency)
                .HasColumnName("currency_code")
                .HasMaxLength(3)
                .IsRequired()
                .HasConversion(c => c.Value, v => CurrencyCode.Create(v));
        });

        builder.Property(x => x.ExpenseShareId)
            .HasColumnName("expense_share_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<ExpenseShareParticipant> builder, ColumnOrder order)
    {
        builder.Property(x => x.CounterpartyId)
            .HasColumnName("counterparty_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<ExpenseShareParticipant> builder)
    {
        builder.HasOne<LedgerCounterparty>()
            .WithMany()
            .HasForeignKey(x => x.CounterpartyId)
            .HasConstraintName("fk_expense_share_participant_counterparty_id")
            .OnDelete(DeleteBehavior.Restrict);
    }

    protected override void ConfigureIndexes(EntityTypeBuilder<ExpenseShareParticipant> builder)
    {
        builder.HasIndex(x => x.ExpenseShareId).HasDatabaseName("ix_expense_share_participant_expense_share_id");
        builder.HasIndex(x => new { x.ExpenseShareId, x.CounterpartyId })
            .IsUnique()
            .HasDatabaseName("ux_expense_share_participant_share_counterparty");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<ExpenseShareParticipant> builder) { }
}