using Janus.Domain.Models.Core.Aggregate.MarketQuotes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class CommodityQuoteConfiguration : JanusConfiguration<CommodityQuote, Guid>
{
    protected override string GetTableName() => "commodity_quote";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<CommodityQuote> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_commodity_quote");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<CommodityQuote> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .HasColumnType("BINARY(16)")
            .HasConversion(
                g => g == null ? null : g.Value.ToByteArray(),
                b => b == null ? null : new Guid(b))
            .HasComment("Optional ledger override; null is platform-wide.");

        builder.Property(x => x.Kind)
            .HasColumnName("kind")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("TINYINT UNSIGNED");

        builder.Property(x => x.QuoteCurrencyCode)
            .HasColumnName("quote_currency_code")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasMaxLength(3)
            .HasColumnType("char(3)");

        builder.Property(x => x.PricePerGramInQuoteCurrency)
            .HasColumnName("price_per_gram")
            .HasColumnOrder(order.Next())
            .HasColumnType("DECIMAL(28,8)")
            .IsRequired();

        builder.Property(x => x.EffectiveOn)
            .HasColumnName("effective_on")
            .HasColumnOrder(order.Next())
            .HasColumnType("date")
            .IsRequired();

        builder.Property(x => x.Source)
            .HasColumnName("source")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("TINYINT UNSIGNED");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<CommodityQuote> builder, ColumnOrder order)
    {
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<CommodityQuote> builder)
    {
    }

    protected override void ConfigureIndexes(EntityTypeBuilder<CommodityQuote> builder)
    {
        builder.HasIndex(x => new { x.LedgerId, x.Kind, x.EffectiveOn })
            .HasDatabaseName("ix_commodity_quote_lookup");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<CommodityQuote> builder)
    {
        builder.Ignore(x => x.DomainEvents);
    }
}