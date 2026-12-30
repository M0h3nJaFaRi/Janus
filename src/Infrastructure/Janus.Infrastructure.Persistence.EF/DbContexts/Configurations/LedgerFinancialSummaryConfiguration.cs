using Janus.Domain.Models.Core.Aggregate.Reporting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class LedgerFinancialSummaryConfiguration : JanusConfiguration<LedgerFinancialSummary, Guid>
{
    protected override string GetTableName() => "ledger_financial_summary";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<LedgerFinancialSummary> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_ledger_financial_summary");
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<LedgerFinancialSummary> builder, ColumnOrder order)
    {
        builder.Property(x => x.PeriodKind).HasColumnName("period_kind").HasColumnOrder(order.Next()).HasColumnType("tinyint unsigned").IsRequired();
        builder.Property(x => x.PeriodStartOn).HasColumnName("period_start_on").HasColumnOrder(order.Next()).HasColumnType("date").IsRequired();
        builder.Property(x => x.PeriodEndOn).HasColumnName("period_end_on").HasColumnOrder(order.Next()).HasColumnType("date").IsRequired();
        builder.Property(x => x.PayloadJson).HasColumnName("payload_json").HasColumnOrder(order.Next()).HasColumnType("longtext").IsRequired();
        builder.Property(x => x.GeneratedAtUtc).HasColumnName("generated_at_utc").HasColumnOrder(order.Next()).IsRequired();
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<LedgerFinancialSummary> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<LedgerFinancialSummary> builder) { }

    protected override void ConfigureIndexes(EntityTypeBuilder<LedgerFinancialSummary> builder)
    {
        builder.HasIndex(x => new { x.LedgerId, x.PeriodKind, x.PeriodStartOn })
            .IsUnique()
            .HasDatabaseName("ux_ledger_financial_summary_period");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<LedgerFinancialSummary> builder) =>
        builder.Ignore(x => x.DomainEvents);
}