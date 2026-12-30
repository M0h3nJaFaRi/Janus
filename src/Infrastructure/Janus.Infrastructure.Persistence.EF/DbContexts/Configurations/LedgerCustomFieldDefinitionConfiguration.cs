using Janus.Domain.Models.Core.Aggregate.CustomFields;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class LedgerCustomFieldDefinitionConfiguration : JanusConfiguration<LedgerCustomFieldDefinition, Guid>
{
    protected override string GetTableName() => "ledger_custom_field_definition";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<LedgerCustomFieldDefinition> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_ledger_custom_field_definition");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<LedgerCustomFieldDefinition> builder, ColumnOrder order)
    {
        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasColumnOrder(order.Next())
            .HasMaxLength(128)
            .IsRequired()
            .HasColumnType("varchar(128)")
            .HasComment("Display name unique per ledger.");

        builder.Property(x => x.ValueType)
            .HasColumnName("value_type")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("tinyint unsigned")
            .HasComment("Typed storage discriminator.");

        builder.Property(x => x.AppliesTo)
            .HasColumnName("applies_to")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("tinyint unsigned")
            .HasComment("Target entity kind.");

        builder.Property(x => x.SelectOptionsJson)
            .HasColumnName("select_options_json")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("varchar(2048)")
            .HasComment("JSON array of SingleSelect option keys.");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<LedgerCustomFieldDefinition> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasComment("Owning ledger.")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<LedgerCustomFieldDefinition> builder)
    {
    }

    protected override void ConfigureIndexes(EntityTypeBuilder<LedgerCustomFieldDefinition> builder)
    {
        builder.HasIndex(x => new { x.LedgerId, x.Name })
            .IsUnique()
            .HasDatabaseName("ux_ledger_custom_field_definition_ledger_id_name");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<LedgerCustomFieldDefinition> builder)
    {
        builder.Ignore(x => x.DomainEvents);
    }
}