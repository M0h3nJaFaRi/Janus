using Janus.Domain.Models.Core.Aggregate.Ingestion;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class ImportProfileConfiguration : JanusConfiguration<ImportProfile, Guid>
{
    protected override string GetTableName() => "import_profile";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<ImportProfile> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_import_profile");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<ImportProfile> builder, ColumnOrder order)
    {
        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasColumnOrder(order.Next())
            .HasMaxLength(128)
            .IsRequired()
            .HasColumnType("varchar(128)");

        builder.Property(x => x.MappingJson)
            .HasColumnName("mapping_json")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("json")
            .HasComment("Column mapping JSON.");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<ImportProfile> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<ImportProfile> builder) { }

    protected override void ConfigureIndexes(EntityTypeBuilder<ImportProfile> builder)
    {
        builder.HasIndex(x => new { x.LedgerId, x.Name })
            .IsUnique()
            .HasDatabaseName("ux_import_profile_ledger_id_name");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<ImportProfile> builder)
    {
        builder.Ignore(x => x.DomainEvents);
    }
}