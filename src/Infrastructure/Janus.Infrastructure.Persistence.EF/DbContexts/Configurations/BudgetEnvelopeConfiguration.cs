using Janus.Domain.Models.Core.Aggregate.BudgetEnvelopes;
using Janus.Domain.Models.Core.Aggregate.Categories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class BudgetEnvelopeConfiguration : JanusConfiguration<BudgetEnvelope, Guid>
{
    protected override string GetTableName() => "budget_envelope";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<BudgetEnvelope> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_budget_envelope");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<BudgetEnvelope> builder, ColumnOrder order)
    {
        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasMaxLength(128)
            .HasColumnType("varchar(128)")
            .HasComment("Envelope display name.");

        builder.Property(x => x.SortOrder)
            .HasColumnName("sort_order")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("INT")
            .HasComment("Sort order in UI.");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<BudgetEnvelope> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasComment("Owning ledger.")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.CategoryId)
            .HasColumnName("category_id")
            .HasColumnOrder(order.Next())
            .HasColumnType("BINARY(16)")
            .HasComment("Optional linked category.")
            .HasConversion(
                g => g.HasValue ? g.Value.ToByteArray() : null,
                b => b == null ? null : new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<BudgetEnvelope> builder)
    {
        builder.HasOne<TransactionCategory>()
            .WithMany()
            .HasForeignKey(x => x.CategoryId)
            .HasConstraintName("fk_budget_envelope_category_id")
            .OnDelete(DeleteBehavior.Restrict);
    }

    protected override void ConfigureIndexes(EntityTypeBuilder<BudgetEnvelope> builder)
    {
        builder.HasIndex(x => x.LedgerId)
            .HasDatabaseName("ix_budget_envelope_ledger_id");

        builder.HasIndex(x => new { x.LedgerId, x.Name })
            .IsUnique()
            .HasDatabaseName("ux_budget_envelope_ledger_name");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<BudgetEnvelope> builder) =>
        builder.Ignore(x => x.DomainEvents);
}