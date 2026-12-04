using Janus.Domain.Models.Core.Aggregate.ChequeBooks.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class ChequeLeafConfiguration : JanusConfiguration<ChequeLeaf, Guid>
{
    protected override string GetTableName() => "cheque_leaf";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<ChequeLeaf> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_cheque_leaf");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<ChequeLeaf> builder, ColumnOrder order)
    {
        builder.Property(x => x.SequenceNumber)
            .HasColumnName("sequence_number")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("INT");

        builder.Property(x => x.SerialNumber)
            .HasColumnName("serial_number")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasMaxLength(32)
            .HasColumnType("varchar(32)");

        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("TINYINT UNSIGNED");

        builder.Property(x => x.IssuedChequeObligationId)
            .HasColumnName("issued_cheque_obligation_id")
            .HasColumnOrder(order.Next())
            .HasColumnType("BINARY(16)")
            .HasConversion(
                g => g.HasValue ? g.Value.ToByteArray() : null,
                b => b == null ? null : new Guid(b));
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<ChequeLeaf> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.ChequeBookId)
            .HasColumnName("cheque_book_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<ChequeLeaf> builder) { }

    protected override void ConfigureIndexes(EntityTypeBuilder<ChequeLeaf> builder)
    {
        builder.HasIndex(x => new { x.ChequeBookId, x.SequenceNumber })
            .IsUnique()
            .HasDatabaseName("ux_cheque_leaf_book_sequence");

        builder.HasIndex(x => new { x.LedgerId, x.Status })
            .HasDatabaseName("ix_cheque_leaf_ledger_status");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<ChequeLeaf> builder) { }
}