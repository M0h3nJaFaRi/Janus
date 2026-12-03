using Janus.Domain.Models.Core.Aggregate.Categories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class TransactionCategoryConfiguration : JanusConfiguration<TransactionCategory, Guid>
{
    protected override string GetTableName() => "transaction_category";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<TransactionCategory> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_transaction_category");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<TransactionCategory> builder, ColumnOrder order)
    {
        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasColumnOrder(order.Next())
            .HasMaxLength(128)
            .IsRequired()
            .HasColumnType("varchar(128)")
            .HasComment("Category display name.");

        builder.Property(x => x.SortOrder)
            .HasColumnName("sort_order")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("INT")
            .HasComment("Sibling ordering.");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<TransactionCategory> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasComment("Owning ledger.")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.ParentId)
            .HasColumnName("parent_id")
            .HasColumnOrder(order.Next())
            .IsRequired(false)
            .HasColumnType("BINARY(16)")
            .HasComment("Parent category.")
            .HasConversion(
                g => g == null ? null : g.Value.ToByteArray(),
                b => b == null ? null : new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<TransactionCategory> builder)
    {
        builder.HasOne<TransactionCategory>()
            .WithMany()
            .HasForeignKey(x => x.ParentId)
            .HasConstraintName("fk_transaction_category_parent_id")
            .OnDelete(DeleteBehavior.Restrict);
    }

    protected override void ConfigureIndexes(EntityTypeBuilder<TransactionCategory> builder)
    {
        builder.HasIndex(x => new { x.LedgerId, x.Name })
            .IsUnique()
            .HasDatabaseName("ux_transaction_category_ledger_id_name");

        builder.HasIndex(x => x.ParentId)
            .HasDatabaseName("ix_transaction_category_parent_id");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<TransactionCategory> builder)
    {
        builder.Ignore(x => x.DomainEvents);
    }
}