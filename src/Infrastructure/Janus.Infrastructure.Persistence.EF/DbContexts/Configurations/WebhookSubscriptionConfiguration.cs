using Janus.Domain.Models.Core.Aggregate.PlatformWebhooks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class WebhookSubscriptionConfiguration : JanusConfiguration<WebhookSubscription, Guid>
{
    protected override string GetTableName() => "webhook_subscription";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<WebhookSubscription> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_webhook_subscription");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<WebhookSubscription> builder, ColumnOrder order)
    {
        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasMaxLength(WebhookSubscription.MaxNameLength)
            .HasColumnType($"varchar({WebhookSubscription.MaxNameLength})")
            .HasComment("Display label for the subscription.");

        builder.Property(x => x.TargetUrl)
            .HasColumnName("target_url")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasMaxLength(WebhookSubscription.MaxUrlLength)
            .HasColumnType($"varchar({WebhookSubscription.MaxUrlLength})")
            .HasComment("HTTPS callback URL.");

        builder.Property(x => x.SigningSecret)
            .HasColumnName("signing_secret")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasMaxLength(WebhookSubscription.MaxSecretLength)
            .HasColumnType($"varchar({WebhookSubscription.MaxSecretLength})")
            .HasComment("HMAC signing secret for outbound deliveries.");

        builder.Property(x => x.IsEnabled)
            .HasColumnName("is_enabled")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("tinyint(1)")
            .HasComment("Whether deliveries are sent for this subscription.");

        builder.Property(x => x.EventFilter)
            .HasColumnName("event_filter")
            .HasColumnOrder(order.Next())
            .HasMaxLength(WebhookSubscription.MaxEventFilterLength)
            .HasColumnType($"varchar({WebhookSubscription.MaxEventFilterLength})")
            .HasComment("Comma-separated event types; null or empty means all events.");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<WebhookSubscription> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b))
            .HasComment("Owning ledger.");
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<WebhookSubscription> builder) { }

    protected override void ConfigureIndexes(EntityTypeBuilder<WebhookSubscription> builder)
    {
        builder.HasIndex(x => x.LedgerId).HasDatabaseName("ix_webhook_subscription_ledger_id");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<WebhookSubscription> builder) =>
        builder.Ignore(x => x.DomainEvents);
}