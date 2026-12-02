using Janus.Domain.Models.Core.Aggregate.Accounts;
using Janus.Domain.Models.Core.Aggregate.JournalEntries.Entities;
using Janus.Domain.Models.Core.Aggregate.Ledgers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class JournalLineConfiguration : JanusConfiguration<JournalLine, Guid>
{
    protected override string GetTableName() => "journal_line";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<JournalLine> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id)
               .HasName("pk_journal_line");

        builder.Property(x => x.Id)
               .HasColumnName("id")
               .HasColumnOrder(order.Next())
               .HasComment("Primary key.")
               .HasColumnType("binary(16)")
               .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<JournalLine> builder, ColumnOrder order)
    {
        builder.Property(x => x.SignedAmount)
               .HasColumnName("amount")
               .HasColumnOrder(order.Next())
               .IsRequired()
               .HasColumnType("decimal(28,8)")
               .HasComment("Signed amount (debit positive).");

        builder.Property(x => x.CurrencyCode)
               .HasColumnName("currency_code")
               .HasColumnOrder(order.Next())
               .HasMaxLength(3)
               .IsRequired()
               .HasColumnType("char(3)")
               .HasComment("ISO 4217 code for the line amount.");

        builder.Property(x => x.FunctionalAmount)
               .HasColumnName("functional_amount")
               .HasColumnOrder(order.Next())
               .IsRequired(false)
               .HasColumnType("decimal(28,8)")
               .HasComment("Amount in ledger base currency when FX applies.");

        builder.Property(x => x.ExchangeRate)
               .HasColumnName("exchange_rate")
               .HasColumnOrder(order.Next())
               .IsRequired(false)
               .HasColumnType("decimal(28,8)")
               .HasComment("Applied exchange rate when line currency differs.");

        builder.Property(x => x.Memo)
               .HasColumnName("memo")
               .HasColumnOrder(order.Next())
               .HasMaxLength(500)
               .IsRequired(false)
               .HasColumnType("varchar(500)")
               .HasComment("Optional line memo.");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<JournalLine> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
               .HasColumnName("ledger_id")
               .HasColumnOrder(order.Next())
               .IsRequired()
               .HasColumnType("binary(16)")
               .HasComment("Ledger tenant key (denormalized for filters).")
               .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.JournalEntryId)
               .HasColumnName("journal_entry_id")
               .HasColumnOrder(order.Next())
               .IsRequired()
               .HasColumnType("binary(16)")
               .HasComment("Parent journal entry identifier.")
               .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.AccountId)
               .HasColumnName("account_id")
               .HasColumnOrder(order.Next())
               .IsRequired()
               .HasColumnType("bigint unsigned")
               .HasComment("Account this line posts to.");
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<JournalLine> builder)
    {
        builder.HasOne<Ledger>()
               .WithMany()
               .HasForeignKey(x => x.LedgerId)
               .HasConstraintName("fk_journal_line_ledger_id")
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Account>()
               .WithMany()
               .HasForeignKey(x => x.AccountId)
               .HasConstraintName("fk_journal_line_account_id")
               .OnDelete(DeleteBehavior.Restrict);
    }

    protected override void ConfigureIndexes(EntityTypeBuilder<JournalLine> builder)
    {
        builder.HasIndex(x => x.AccountId)
               .HasDatabaseName("ix_journal_line_account_id");

        builder.HasIndex(x => x.JournalEntryId)
               .HasDatabaseName("ix_journal_line_journal_entry_id");

        builder.HasIndex(x => new { x.LedgerId, x.AccountId })
               .HasDatabaseName("ix_journal_line_ledger_id_account_id");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<JournalLine> builder)
    {
        builder.Ignore(x => x.DomainEvents);
    }
}