using Janus.Domain.Models.Core.Aggregate.Obligations;
using Janus.Domain.Models.Core.Aggregate.Obligations.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class ObligationConfiguration : JanusConfiguration<Obligation, Guid>
{
    protected override string GetTableName() => "obligation";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<Obligation> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_obligation");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<Obligation> builder, ColumnOrder order)
    {
        builder.Property(x => x.Kind)
            .HasColumnName("kind")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("TINYINT UNSIGNED")
            .HasComment("Obligation kind (ref: ObligationKind).");

        builder.Property(x => x.Direction)
            .HasColumnName("direction")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("TINYINT UNSIGNED")
            .HasComment("Payable vs receivable.");

        builder.Property(x => x.Title)
            .HasColumnName("title")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasMaxLength(256)
            .HasColumnType("varchar(256)");

        builder.Property(x => x.Memo)
            .HasColumnName("memo")
            .HasColumnOrder(order.Next())
            .HasMaxLength(512)
            .HasColumnType("varchar(512)");

        builder.Property(x => x.ObligationAccountId)
            .HasColumnName("obligation_account_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("bigint unsigned");

        builder.Property(x => x.CurrencyCode)
            .HasColumnName("currency_code")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasMaxLength(3)
            .HasColumnType("char(3)");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<Obligation> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasComment("Owning ledger.")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<Obligation> builder)
    {
        builder.HasMany<ObligationInstallment>("_installments")
            .WithOne()
            .HasForeignKey(x => x.ObligationId)
            .HasConstraintName("fk_obligation_installment_obligation_id")
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<ObligationCheque>("_cheque")
            .WithOne()
            .HasForeignKey<ObligationCheque>(x => x.Id)
            .HasConstraintName("fk_obligation_cheque_obligation_id")
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<ObligationPromissoryNote>("_promissoryNote")
            .WithOne()
            .HasForeignKey<ObligationPromissoryNote>(x => x.Id)
            .HasConstraintName("fk_obligation_promissory_note_obligation_id")
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<ObligationBankGuarantee>("_bankGuarantee")
            .WithOne()
            .HasForeignKey<ObligationBankGuarantee>(x => x.Id)
            .HasConstraintName("fk_obligation_bank_guarantee_obligation_id")
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<ObligationUtilityBill>("_utilityBill")
            .WithOne()
            .HasForeignKey<ObligationUtilityBill>(x => x.Id)
            .HasConstraintName("fk_obligation_utility_bill_obligation_id")
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<ObligationSubscription>("_subscription")
            .WithOne()
            .HasForeignKey<ObligationSubscription>(x => x.Id)
            .HasConstraintName("fk_obligation_subscription_obligation_id")
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<ObligationInsurancePolicy>("_insurancePolicy")
            .WithOne()
            .HasForeignKey<ObligationInsurancePolicy>(x => x.Id)
            .HasConstraintName("fk_obligation_insurance_policy_obligation_id")
            .OnDelete(DeleteBehavior.Cascade);
    }

    protected override void ConfigureIndexes(EntityTypeBuilder<Obligation> builder)
    {
        builder.HasIndex(x => x.LedgerId)
            .HasDatabaseName("ix_obligation_ledger_id");

        builder.HasIndex(x => new { x.LedgerId, x.Kind })
            .HasDatabaseName("ix_obligation_ledger_kind");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<Obligation> builder)
    {
        builder.Ignore(x => x.Installments);
        builder.Ignore(x => x.Cheque);
        builder.Ignore(x => x.PromissoryNote);
        builder.Ignore(x => x.BankGuarantee);
        builder.Ignore(x => x.UtilityBill);
        builder.Ignore(x => x.Subscription);
        builder.Ignore(x => x.InsurancePolicy);
        builder.Ignore(x => x.DomainEvents);
    }
}