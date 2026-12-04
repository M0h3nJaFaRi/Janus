using Janus.Domain.Models.Core.Aggregate.ChequeBooks;
using Janus.Domain.Models.Core.Aggregate.ChequeBooks.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class ChequeBookConfiguration : JanusConfiguration<ChequeBook, Guid>
{
    protected override string GetTableName() => "cheque_book";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<ChequeBook> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_cheque_book");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<ChequeBook> builder, ColumnOrder order)
    {
        builder.Property(x => x.Title)
            .HasColumnName("title")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasMaxLength(256)
            .HasColumnType("varchar(256)");

        builder.Property(x => x.BankName)
            .HasColumnName("bank_name")
            .HasColumnOrder(order.Next())
            .HasMaxLength(128)
            .HasColumnType("varchar(128)");

        builder.Property(x => x.SerialStart)
            .HasColumnName("serial_start")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasMaxLength(32)
            .HasColumnType("varchar(32)");

        builder.Property(x => x.LeafCount)
            .HasColumnName("leaf_count")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("INT");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<ChequeBook> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<ChequeBook> builder)
    {
        builder.HasMany<ChequeLeaf>("_leaves")
            .WithOne()
            .HasForeignKey(x => x.ChequeBookId)
            .HasConstraintName("fk_cheque_leaf_cheque_book_id")
            .OnDelete(DeleteBehavior.Cascade);
    }

    protected override void ConfigureIndexes(EntityTypeBuilder<ChequeBook> builder)
    {
        builder.HasIndex(x => x.LedgerId)
            .HasDatabaseName("ix_cheque_book_ledger_id");

        builder.HasIndex(x => new { x.LedgerId, x.Title })
            .HasDatabaseName("ix_cheque_book_ledger_title");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<ChequeBook> builder)
    {
        builder.Ignore(x => x.Leaves);
        builder.Ignore(x => x.DomainEvents);
    }
}