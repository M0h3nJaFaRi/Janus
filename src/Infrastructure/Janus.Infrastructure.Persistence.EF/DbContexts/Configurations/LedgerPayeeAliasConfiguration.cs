using Janus.Domain.Models.Core.Aggregate.Payees;
using Janus.Domain.Models.Core.Aggregate.Payees.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class LedgerPayeeAliasConfiguration : JanusConfiguration<LedgerPayeeAlias, Guid>
{
    protected override string GetTableName() => "ledger_payee_alias";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<LedgerPayeeAlias> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_ledger_payee_alias");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<LedgerPayeeAlias> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerPayeeId)
            .HasColumnName("ledger_payee_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.AliasText)
            .HasColumnName("alias_text")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasMaxLength(500)
            .HasColumnType("varchar(500)")
            .HasComment("Raw memo or payee string.");

        builder.Property(x => x.AliasNormalized)
            .HasColumnName("alias_normalized")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasMaxLength(500)
            .HasColumnType("varchar(500)")
            .HasComment("Normalized alias for lookup.");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<LedgerPayeeAlias> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasComment("Owning ledger.")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<LedgerPayeeAlias> builder)
    {
        builder.HasOne<LedgerPayee>()
            .WithMany()
            .HasForeignKey(x => x.LedgerPayeeId)
            .HasConstraintName("fk_ledger_payee_alias_ledger_payee_id")
            .OnDelete(DeleteBehavior.Restrict);
    }

    protected override void ConfigureIndexes(EntityTypeBuilder<LedgerPayeeAlias> builder)
    {
        builder.HasIndex(x => new { x.LedgerId, x.AliasNormalized })
            .IsUnique()
            .HasDatabaseName("ux_ledger_payee_alias_ledger_id_alias_normalized");

        builder.HasIndex(x => new { x.LedgerId, x.LedgerPayeeId })
            .HasDatabaseName("ix_ledger_payee_alias_ledger_id_ledger_payee_id");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<LedgerPayeeAlias> builder) { }
}