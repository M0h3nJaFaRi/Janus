using Janus.Domain.Models.Core.Aggregate.LedgerTransactions;
using Janus.Domain.Models.Core.Aggregate.Tags;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class LedgerTransactionTagLinkConfiguration : JanusConfiguration<LedgerTransactionTagLink, Guid>
{
    protected override string GetTableName() => "ledger_transaction_tag_link";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<LedgerTransactionTagLink> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_ledger_transaction_tag_link");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<LedgerTransactionTagLink> builder, ColumnOrder order)
    {
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<LedgerTransactionTagLink> builder, ColumnOrder order)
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

        builder.Property(x => x.TagId)
            .HasColumnName("tag_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<LedgerTransactionTagLink> builder)
    {
        builder.HasOne<LedgerTransaction>()
            .WithMany()
            .HasForeignKey(x => x.LedgerTransactionId)
            .HasConstraintName("fk_ledger_transaction_tag_link_transaction_id")
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<TransactionTag>()
            .WithMany()
            .HasForeignKey(x => x.TagId)
            .HasConstraintName("fk_ledger_transaction_tag_link_tag_id")
            .OnDelete(DeleteBehavior.Restrict);
    }

    protected override void ConfigureIndexes(EntityTypeBuilder<LedgerTransactionTagLink> builder)
    {
        builder.HasIndex(x => new { x.LedgerTransactionId, x.TagId })
            .IsUnique()
            .HasDatabaseName("ux_ledger_transaction_tag_link_transaction_tag");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<LedgerTransactionTagLink> builder) { }
}