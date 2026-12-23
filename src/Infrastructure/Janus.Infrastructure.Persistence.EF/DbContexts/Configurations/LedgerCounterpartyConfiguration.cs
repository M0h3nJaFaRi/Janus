using Janus.Domain.Models.Core.Aggregate.Counterparties;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class LedgerCounterpartyConfiguration : JanusConfiguration<LedgerCounterparty, Guid>
{
    protected override string GetTableName() => "ledger_counterparty";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<LedgerCounterparty> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_ledger_counterparty");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<LedgerCounterparty> builder, ColumnOrder order)
    {
        builder.Property(x => x.DisplayName)
            .HasColumnName("display_name")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasMaxLength(256)
            .HasColumnType("varchar(256)");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<LedgerCounterparty> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<LedgerCounterparty> builder) { }

    protected override void ConfigureIndexes(EntityTypeBuilder<LedgerCounterparty> builder)
    {
        builder.HasIndex(x => x.LedgerId).HasDatabaseName("ix_ledger_counterparty_ledger_id");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<LedgerCounterparty> builder) =>
        builder.Ignore(x => x.DomainEvents);
}