using Janus.Domain.Models.Core.Aggregate.BudgetPeriods;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class BudgetPeriodConfiguration : JanusConfiguration<BudgetPeriod, Guid>
{
    protected override string GetTableName() => "budget_period";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<BudgetPeriod> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_budget_period");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<BudgetPeriod> builder, ColumnOrder order)
    {
        builder.Property(x => x.CalendarKind)
            .HasColumnName("calendar_kind")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("TINYINT UNSIGNED")
            .HasComment("Period calendar kind.");

        builder.Property(x => x.JalaliYear)
            .HasColumnName("jalali_year")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("INT")
            .HasComment("Jalali year when calendar is Jalali.");

        builder.Property(x => x.JalaliMonth)
            .HasColumnName("jalali_month")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("TINYINT UNSIGNED")
            .HasComment("Jalali month 1-12.");

        builder.Property(x => x.StartOn)
            .HasColumnName("start_on")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DATE")
            .HasComment("Inclusive period start.");

        builder.Property(x => x.EndOn)
            .HasColumnName("end_on")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DATE")
            .HasComment("Inclusive period end.");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<BudgetPeriod> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasComment("Owning ledger.")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<BudgetPeriod> builder) { }

    protected override void ConfigureIndexes(EntityTypeBuilder<BudgetPeriod> builder)
    {
        builder.HasIndex(x => new { x.LedgerId, x.CalendarKind, x.JalaliYear, x.JalaliMonth })
            .IsUnique()
            .HasDatabaseName("ux_budget_period_ledger_jalali");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<BudgetPeriod> builder) =>
        builder.Ignore(x => x.DomainEvents);
}