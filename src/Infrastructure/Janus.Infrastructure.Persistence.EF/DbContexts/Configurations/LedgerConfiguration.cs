using Janus.Domain.Models.Core.Aggregate.Ledgers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class LedgerConfiguration : JanusConfiguration<Ledger, Guid>
{
    protected override string GetTableName() => nameof(Ledger).ToLowerInvariant();

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<Ledger> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id)
               .HasName($"pk_{nameof(Ledger).ToLowerInvariant()}");

        builder.Property(x => x.Id)
               .HasColumnName(nameof(Ledger.Id).ToLowerInvariant())
               .HasColumnOrder(order.Next())
               .HasComment("Primary key.")
               .HasColumnType("binary(16)")
               .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<Ledger> builder, ColumnOrder order)
    {
        builder.Property(x => x.Name)
               .HasColumnName(nameof(Ledger.Name).ToLowerInvariant())
               .HasColumnOrder(order.Next())
               .HasMaxLength(500)
               .IsRequired()
               .HasColumnType("varchar(500)")
               .HasComment("Ledger display name.");

        builder.Property(x => x.BaseCurrencyCode)
               .HasColumnName("base_currency_code")
               .HasColumnOrder(order.Next())
               .HasMaxLength(3)
               .IsRequired()
               .HasColumnType("char(3)")
               .HasComment("ISO 4217 functional currency.");

        builder.Property(x => x.EncryptionMode)
               .HasColumnName("encryption_mode")
               .HasColumnOrder(order.Next())
               .IsRequired()
               .HasColumnType("tinyint unsigned")
               .HasComment("Reserved encryption policy (EncryptionMode).");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<Ledger> builder, ColumnOrder order)
    {
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<Ledger> builder)
    {
    }

    protected override void ConfigureIndexes(EntityTypeBuilder<Ledger> builder)
    {
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<Ledger> builder)
    {
        builder.Ignore(x => x.Members);
        builder.Ignore(x => x.DomainEvents);
    }
}