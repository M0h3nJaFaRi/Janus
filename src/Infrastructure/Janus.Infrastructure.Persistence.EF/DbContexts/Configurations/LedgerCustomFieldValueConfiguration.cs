using Janus.Domain.Models.Core.Aggregate.CustomFields;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class LedgerCustomFieldValueConfiguration : JanusConfiguration<LedgerCustomFieldValue, Guid>
{
    protected override string GetTableName() => "ledger_custom_field_value";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<LedgerCustomFieldValue> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_ledger_custom_field_value");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<LedgerCustomFieldValue> builder, ColumnOrder order)
    {
        builder.Property(x => x.ValueText)
            .HasColumnName("value_text")
            .HasColumnOrder(order.Next())
            .HasMaxLength(500)
            .HasColumnType("varchar(500)")
            .HasComment("Text value.");

        builder.Property(x => x.ValueNumber)
            .HasColumnName("value_number")
            .HasColumnOrder(order.Next())
            .HasColumnType("decimal(28,8)")
            .HasComment("Numeric value.");

        builder.Property(x => x.ValueBoolean)
            .HasColumnName("value_boolean")
            .HasColumnOrder(order.Next())
            .HasColumnType("bit(1)")
            .HasComment("Boolean value.");

        builder.Property(x => x.ValueDate)
            .HasColumnName("value_date")
            .HasColumnOrder(order.Next())
            .HasColumnType("date")
            .HasComment("Date value.");

        builder.Property(x => x.ValueOptionKey)
            .HasColumnName("value_option_key")
            .HasColumnOrder(order.Next())
            .HasMaxLength(64)
            .HasColumnType("varchar(64)")
            .HasComment("SingleSelect option key.");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<LedgerCustomFieldValue> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasComment("Owning ledger.")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.DefinitionId)
            .HasColumnName("definition_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasComment("Field definition.")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.LedgerTransactionId)
            .HasColumnName("ledger_transaction_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasComment("Transaction receiving the value.")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<LedgerCustomFieldValue> builder)
    {
    }

    protected override void ConfigureIndexes(EntityTypeBuilder<LedgerCustomFieldValue> builder)
    {
        builder.HasIndex(x => new { x.LedgerId, x.DefinitionId, x.LedgerTransactionId })
            .IsUnique()
            .HasDatabaseName("ux_ledger_custom_field_value_ledger_definition_transaction");

        builder.HasIndex(x => new { x.LedgerId, x.LedgerTransactionId })
            .HasDatabaseName("ix_ledger_custom_field_value_ledger_id_transaction_id");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<LedgerCustomFieldValue> builder)
    {
        builder.Ignore(x => x.DomainEvents);
    }
}