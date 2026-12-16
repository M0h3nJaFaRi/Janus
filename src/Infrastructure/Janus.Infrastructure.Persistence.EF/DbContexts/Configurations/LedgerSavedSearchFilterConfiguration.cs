using Janus.Domain.Models.Core.Aggregate.SavedSearches;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class LedgerSavedSearchFilterConfiguration : JanusConfiguration<LedgerSavedSearchFilter, Guid>
{
    protected override string GetTableName() => "ledger_saved_search_filter";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<LedgerSavedSearchFilter> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_ledger_saved_search_filter");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<LedgerSavedSearchFilter> builder, ColumnOrder order)
    {
        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasMaxLength(500)
            .HasColumnType("varchar(500)")
            .HasComment("User-visible filter name.");

        builder.Property(x => x.QuerySpecJson)
            .HasColumnName("query_spec_json")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("json")
            .HasComment("Serialized LedgerTransactionSearchSpec.");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<LedgerSavedSearchFilter> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasComment("Owning ledger.")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<LedgerSavedSearchFilter> builder) { }

    protected override void ConfigureIndexes(EntityTypeBuilder<LedgerSavedSearchFilter> builder)
    {
        builder.HasIndex(x => new { x.LedgerId, x.Name })
            .IsUnique()
            .HasDatabaseName("ux_ledger_saved_search_filter_ledger_id_name");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<LedgerSavedSearchFilter> builder)
    {
        builder.Ignore(x => x.DomainEvents);
    }
}