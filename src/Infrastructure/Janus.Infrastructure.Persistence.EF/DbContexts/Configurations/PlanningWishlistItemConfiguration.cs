using Janus.Domain.Models.Core.Aggregate.Planning;
using Janus.Domain.Models.Core.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class PlanningWishlistItemConfiguration : JanusConfiguration<PlanningWishlistItem, Guid>
{
    protected override string GetTableName() => "planning_wishlist_item";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<PlanningWishlistItem> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_planning_wishlist_item");
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<PlanningWishlistItem> builder, ColumnOrder order)
    {
        builder.Property(x => x.Title).HasColumnName("title").HasColumnOrder(order.Next()).IsRequired().HasMaxLength(200);
        builder.ComplexProperty(x => x.TargetAmount, money =>
        {
            money.Property(m => m.Amount).HasColumnName("target_amount").HasColumnType("decimal(28,8)").IsRequired();
            money.Property(m => m.Currency)
                .HasColumnName("currency_code")
                .HasMaxLength(3)
                .IsRequired()
                .HasConversion(c => c.Value, v => CurrencyCode.Create(v));
        });
        builder.Property(x => x.PriorityOrder).HasColumnName("priority_order").HasColumnOrder(order.Next()).IsRequired();
        builder.Property(x => x.TargetOn).HasColumnName("target_on").HasColumnOrder(order.Next()).HasColumnType("date");
        builder.Property(x => x.IsPurchased).HasColumnName("is_purchased").HasColumnOrder(order.Next()).IsRequired();
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<PlanningWishlistItem> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<PlanningWishlistItem> builder) { }

    protected override void ConfigureIndexes(EntityTypeBuilder<PlanningWishlistItem> builder) =>
        builder.HasIndex(x => x.LedgerId).HasDatabaseName("ix_planning_wishlist_item_ledger_id");

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<PlanningWishlistItem> builder) =>
        builder.Ignore(x => x.DomainEvents);
}