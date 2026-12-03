using Janus.Domain.Models.Core.Aggregate.Categories;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class LedgerTransactionCategorySplitConfiguration : JanusConfiguration<LedgerTransactionCategorySplit, Guid>
{
    protected override string GetTableName() => "ledger_transaction_category_split";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<LedgerTransactionCategorySplit> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_ledger_transaction_category_split");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<LedgerTransactionCategorySplit> builder, ColumnOrder order)
    {
        builder.Property(x => x.Amount)
            .HasColumnName("amount")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DECIMAL(28,8)")
            .HasComment("Split amount.");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<LedgerTransactionCategorySplit> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.LedgerTransactionId)
            .HasColumnName("ledger_transaction_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.CategoryId)
            .HasColumnName("category_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<LedgerTransactionCategorySplit> builder)
    {
        builder.HasOne<LedgerTransaction>()
            .WithMany()
            .HasForeignKey(x => x.LedgerTransactionId)
            .HasConstraintName("fk_ledger_transaction_category_split_transaction_id")
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<TransactionCategory>()
            .WithMany()
            .HasForeignKey(x => x.CategoryId)
            .HasConstraintName("fk_ledger_transaction_category_split_category_id")
            .OnDelete(DeleteBehavior.Restrict);
    }

    protected override void ConfigureIndexes(EntityTypeBuilder<LedgerTransactionCategorySplit> builder)
    {
        builder.HasIndex(x => x.LedgerTransactionId)
            .HasDatabaseName("ix_ledger_transaction_category_split_transaction_id");
        builder.HasIndex(x => new { x.LedgerId, x.CategoryId })
            .HasDatabaseName("ix_ledger_transaction_category_split_ledger_id_category_id");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<LedgerTransactionCategorySplit> builder) { }
}