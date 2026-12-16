using Janus.Domain.Models.Core.Aggregate.Payees;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class LedgerPayeeConfiguration : JanusConfiguration<LedgerPayee, Guid>
{
    protected override string GetTableName() => "ledger_payee";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<LedgerPayee> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_ledger_payee");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<LedgerPayee> builder, ColumnOrder order)
    {
        builder.Property(x => x.DisplayName)
            .HasColumnName("display_name")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasMaxLength(500)
            .HasColumnType("varchar(500)")
            .HasComment("Canonical payee label.");

        builder.Property(x => x.NormalizedKey)
            .HasColumnName("normalized_key")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasMaxLength(500)
            .HasColumnType("varchar(500)")
            .HasComment("Normalized lookup key for deduplication.");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<LedgerPayee> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasComment("Owning ledger.")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<LedgerPayee> builder) { }

    protected override void ConfigureIndexes(EntityTypeBuilder<LedgerPayee> builder)
    {
        builder.HasIndex(x => new { x.LedgerId, x.NormalizedKey })
            .IsUnique()
            .HasDatabaseName("ux_ledger_payee_ledger_id_normalized_key");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<LedgerPayee> builder)
    {
        builder.Ignore(x => x.DomainEvents);
    }
}