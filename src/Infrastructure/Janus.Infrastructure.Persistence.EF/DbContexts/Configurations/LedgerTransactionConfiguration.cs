using Janus.Domain.Models.Core.Aggregate.JournalEntries;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions;
using Janus.Domain.Models.Core.Aggregate.Ledgers;
using Janus.Domain.Models.Core.Aggregate.Projects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class LedgerTransactionConfiguration : JanusConfiguration<LedgerTransaction, Guid>
{
  protected override string GetTableName() => "ledger_transaction";

  protected override void ConfigurePrimaryKey(EntityTypeBuilder<LedgerTransaction> builder, ColumnOrder order)
  {
    builder.HasKey(x => x.Id).HasName("pk_ledger_transaction");
    builder.Property(x => x.Id)
      .HasColumnName("id")
      .HasColumnOrder(order.Next())
      .HasColumnType("binary(16)")
      .HasConversion(g => g.ToByteArray(), b => new Guid(b))
      .HasComment("Primary key.");
  }

  protected override void ConfigureNormalColumns(EntityTypeBuilder<LedgerTransaction> builder, ColumnOrder order)
  {
    builder.Property(x => x.Kind)
      .HasColumnName("kind")
      .HasColumnOrder(order.Next())
      .HasColumnType("tinyint unsigned")
      .IsRequired()
      .HasComment("Income, expense, or transfer.");

    builder.Property(x => x.JournalEntryId)
      .HasColumnName("journal_entry_id")
      .HasColumnOrder(order.Next())
      .HasColumnType("binary(16)")
      .HasConversion(g => g.ToByteArray(), b => new Guid(b))
      .IsRequired()
      .HasComment("Underlying posted journal entry.");

    builder.Property(x => x.OccurredOn)
      .HasColumnName("occurred_on")
      .HasColumnOrder(order.Next())
      .HasColumnType("date")
      .IsRequired()
      .HasComment("Business date.");

    builder.Property(x => x.Amount)
      .HasColumnName("amount")
      .HasColumnOrder(order.Next())
      .HasColumnType("decimal(28,8)")
      .IsRequired()
      .HasComment("Positive user amount.");

    builder.Property(x => x.CurrencyCode)
      .HasColumnName("currency_code")
      .HasColumnOrder(order.Next())
      .HasMaxLength(3)
      .HasColumnType("char(3)")
      .IsRequired()
      .HasComment("ISO 4217 for amount.");

    builder.Property(x => x.PrimaryAccountId)
      .HasColumnName("primary_account_id")
      .HasColumnOrder(order.Next())
      .HasColumnType("bigint unsigned")
      .IsRequired();

    builder.Property(x => x.CounterAccountId)
      .HasColumnName("counter_account_id")
      .HasColumnOrder(order.Next())
      .HasColumnType("bigint unsigned")
      .IsRequired();

    builder.Property(x => x.Memo)
      .HasColumnName("memo")
      .HasColumnOrder(order.Next())
      .HasMaxLength(500)
      .HasColumnType("varchar(500)")
      .IsRequired(false);

    builder.Property(x => x.ProjectId)
      .HasColumnName("project_id")
      .HasColumnOrder(order.Next())
      .HasColumnType("binary(16)")
      .HasConversion(
        g => g.HasValue ? g.Value.ToByteArray() : null,
        b => b == null ? null : new Guid(b))
      .IsRequired(false);
  }

  protected override void ConfigureForeignKeys(EntityTypeBuilder<LedgerTransaction> builder, ColumnOrder order)
  {
    builder.Property(x => x.LedgerId)
      .HasColumnName("ledger_id")
      .HasColumnOrder(order.Next())
      .HasColumnType("binary(16)")
      .HasConversion(g => g.ToByteArray(), b => new Guid(b))
      .IsRequired()
      .HasComment("Ledger tenant.");
  }

  protected override void ConfigureRelationships(EntityTypeBuilder<LedgerTransaction> builder)
  {
    builder.HasOne<Ledger>()
      .WithMany()
      .HasForeignKey(x => x.LedgerId)
      .HasConstraintName("fk_ledger_transaction_ledger_id")
      .OnDelete(DeleteBehavior.Restrict);

    builder.HasOne<JournalEntry>()
      .WithMany()
      .HasForeignKey(x => x.JournalEntryId)
      .HasConstraintName("fk_ledger_transaction_journal_entry_id")
      .OnDelete(DeleteBehavior.Restrict);

    builder.HasOne<LedgerProject>()
      .WithMany()
      .HasForeignKey(x => x.ProjectId)
      .HasConstraintName("fk_ledger_transaction_project_id")
      .OnDelete(DeleteBehavior.SetNull);

    builder.HasMany<LedgerTransactionCategorySplit>("_categorySplits")
      .WithOne()
      .HasForeignKey(x => x.LedgerTransactionId)
      .HasConstraintName("fk_ledger_transaction_category_split_transaction_id")
      .OnDelete(DeleteBehavior.Cascade);

    builder.HasMany<LedgerTransactionTagLink>("_tagLinks")
      .WithOne()
      .HasForeignKey(x => x.LedgerTransactionId)
      .HasConstraintName("fk_ledger_transaction_tag_link_transaction_id")
      .OnDelete(DeleteBehavior.Cascade);
  }

  protected override void ConfigureIndexes(EntityTypeBuilder<LedgerTransaction> builder)
  {
    builder.HasIndex(x => x.LedgerId).HasDatabaseName("ix_ledger_transaction_ledger_id");
    builder.HasIndex(x => x.JournalEntryId).HasDatabaseName("ix_ledger_transaction_journal_entry_id");
    builder.HasIndex(x => new { x.LedgerId, x.OccurredOn }).HasDatabaseName("ix_ledger_transaction_ledger_id_occurred_on");
    builder.HasIndex(x => new { x.LedgerId, x.Kind, x.OccurredOn }).HasDatabaseName("ix_ledger_transaction_ledger_id_kind_occurred_on");
    builder.HasIndex(x => new { x.LedgerId, x.ProjectId }).HasDatabaseName("ix_ledger_transaction_ledger_id_project_id");
  }

  protected override void ConfigureIgnoredProperties(EntityTypeBuilder<LedgerTransaction> builder)
  {
    builder.Ignore(x => x.CategorySplits);
    builder.Ignore(x => x.TagLinks);
    builder.Ignore(x => x.DomainEvents);
  }
}