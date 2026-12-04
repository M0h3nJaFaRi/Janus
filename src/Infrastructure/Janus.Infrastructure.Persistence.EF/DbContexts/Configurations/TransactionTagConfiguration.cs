using Janus.Domain.Models.Core.Aggregate.Tags;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class TransactionTagConfiguration : JanusConfiguration<TransactionTag, Guid>
{
    protected override string GetTableName() => "transaction_tag";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<TransactionTag> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_transaction_tag");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<TransactionTag> builder, ColumnOrder order)
    {
        builder.Property(x => x.Name)
               .HasColumnName("name")
               .HasColumnOrder(order.Next())
               .HasMaxLength(64)
               .IsRequired()
               .HasColumnType("varchar(64)")
               .HasComment("Tag name.");

        builder.Property(x => x.IsTaxDeductible)
               .HasColumnName("is_tax_deductible")
               .HasColumnOrder(order.Next())
               .IsRequired()
               .HasColumnType("bit(1)")
               .HasComment("RPT-07: include linked expenses on tax-deductible report.");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<TransactionTag> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasComment("Owning ledger.")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<TransactionTag> builder) { }

    protected override void ConfigureIndexes(EntityTypeBuilder<TransactionTag> builder)
    {
        builder.HasIndex(x => new { x.LedgerId, x.Name })
            .IsUnique()
            .HasDatabaseName("ux_transaction_tag_ledger_id_name");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<TransactionTag> builder)
    {
        builder.Ignore(x => x.DomainEvents);
    }
}