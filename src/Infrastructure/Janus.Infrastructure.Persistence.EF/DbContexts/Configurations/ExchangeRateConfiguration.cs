using Janus.Domain.Models.Core.Aggregate.ExchangeRates;
using Janus.Domain.Models.Core.Aggregate.ExchangeRates.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class ExchangeRateConfiguration : JanusConfiguration<ExchangeRate, Guid>
{
    protected override string GetTableName() => "exchange_rate";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<ExchangeRate> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_exchange_rate");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<ExchangeRate> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .HasColumnType("BINARY(16)")
            .HasConversion(
                g => g == null ? null : g.Value.ToByteArray(),
                b => b == null ? null : new Guid(b))
            .HasComment("Optional ledger override; null is platform-wide.");

        builder.Property(x => x.BaseCurrencyCode)
            .HasColumnName("base_currency_code")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasMaxLength(3)
            .HasColumnType("char(3)")
            .HasComment("1 base = rate quote.");

        builder.Property(x => x.QuoteCurrencyCode)
            .HasColumnName("quote_currency_code")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasMaxLength(3)
            .HasColumnType("char(3)")
            .HasComment("Quote currency.");

        builder.Property(x => x.Rate)
            .HasColumnName("rate")
            .HasColumnOrder(order.Next())
            .HasColumnType("DECIMAL(28,8)")
            .IsRequired()
            .HasComment("Units of quote per one unit of base.");

        builder.Property(x => x.EffectiveAtUtc)
            .HasColumnName("effective_at")
            .HasColumnOrder(order.Next())
            .HasColumnType("datetime(6)")
            .IsRequired()
            .HasComment("UTC instant from which this rate applies (inclusive).");

        builder.Property(x => x.Source)
            .HasColumnName("source")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("TINYINT UNSIGNED")
            .HasComment("Rate source (ref: ExchangeRateSource).");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<ExchangeRate> builder, ColumnOrder order)
    {
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<ExchangeRate> builder)
    {
    }

    protected override void ConfigureIndexes(EntityTypeBuilder<ExchangeRate> builder)
    {
        builder.HasIndex(x => new { x.LedgerId, x.BaseCurrencyCode, x.QuoteCurrencyCode, x.EffectiveAtUtc })
            .HasDatabaseName("ix_exchange_rate_lookup");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<ExchangeRate> builder)
    {
        builder.Ignore(x => x.DomainEvents);
    }
}