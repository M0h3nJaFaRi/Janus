using Janus.Domain.Models.Core.Aggregate.Projects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class LedgerProjectConfiguration : JanusConfiguration<LedgerProject, Guid>
{
    protected override string GetTableName() => "ledger_project";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<LedgerProject> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_ledger_project");
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<LedgerProject> builder, ColumnOrder order)
    {
        builder.Property(x => x.Name).HasColumnName("name").HasColumnOrder(order.Next()).IsRequired().HasMaxLength(200);
        builder.Property(x => x.Kind).HasColumnName("kind").HasColumnOrder(order.Next()).HasColumnType("tinyint unsigned").IsRequired();
        builder.Property(x => x.CurrencyCode)
            .HasColumnName("currency_code")
            .HasColumnOrder(order.Next())
            .HasMaxLength(3)
            .HasConversion(
                c => c != null ? c.Value : null,
                v => v != null ? Domain.Models.Core.ValueObjects.CurrencyCode.Create(v) : null);
        builder.Property(x => x.BudgetAmount).HasColumnName("budget_amount").HasColumnOrder(order.Next()).HasColumnType("decimal(28,8)");
        builder.Property(x => x.StartsOn).HasColumnName("starts_on").HasColumnOrder(order.Next()).HasColumnType("date");
        builder.Property(x => x.EndsOn).HasColumnName("ends_on").HasColumnOrder(order.Next()).HasColumnType("date");
        builder.Property(x => x.Notes).HasColumnName("notes").HasColumnOrder(order.Next()).HasMaxLength(2000);
        builder.Property(x => x.IsArchived).HasColumnName("is_archived").HasColumnOrder(order.Next()).IsRequired();
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<LedgerProject> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<LedgerProject> builder) { }

    protected override void ConfigureIndexes(EntityTypeBuilder<LedgerProject> builder) =>
        builder.HasIndex(x => x.LedgerId).HasDatabaseName("ix_ledger_project_ledger_id");

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<LedgerProject> builder) =>
        builder.Ignore(x => x.DomainEvents);
}