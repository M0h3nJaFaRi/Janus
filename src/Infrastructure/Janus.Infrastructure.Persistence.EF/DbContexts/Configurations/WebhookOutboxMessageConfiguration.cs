using Janus.Domain.Models.Core.Aggregate.PlatformWebhooks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class WebhookOutboxMessageConfiguration : JanusConfiguration<WebhookOutboxMessage, Guid>
{
    protected override string GetTableName() => "webhook_outbox";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<WebhookOutboxMessage> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_webhook_outbox");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<WebhookOutboxMessage> builder, ColumnOrder order)
    {
        builder.Property(x => x.WebhookSubscriptionId)
            .HasColumnName("webhook_subscription_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.DeliveryId)
            .HasColumnName("delivery_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.EventType)
            .HasColumnName("event_type")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasMaxLength(WebhookOutboxMessage.MaxEventTypeLength)
            .HasColumnType($"varchar({WebhookOutboxMessage.MaxEventTypeLength})");

        builder.Property(x => x.PayloadJson)
            .HasColumnName("payload_json")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasMaxLength(WebhookOutboxMessage.MaxPayloadLength)
            .HasColumnType($"varchar({WebhookOutboxMessage.MaxPayloadLength})");

        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("TINYINT UNSIGNED");

        builder.Property(x => x.AttemptCount)
            .HasColumnName("attempt_count")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("INT");

        builder.Property(x => x.NextAttemptAtUtc)
            .HasColumnName("next_attempt_at_utc")
            .HasColumnOrder(order.Next())
            .HasColumnType("datetime(6)");

        builder.Property(x => x.LastError)
            .HasColumnName("last_error")
            .HasColumnOrder(order.Next())
            .HasMaxLength(WebhookOutboxMessage.MaxLastErrorLength)
            .HasColumnType($"varchar({WebhookOutboxMessage.MaxLastErrorLength})");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<WebhookOutboxMessage> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<WebhookOutboxMessage> builder) { }

    protected override void ConfigureIndexes(EntityTypeBuilder<WebhookOutboxMessage> builder)
    {
        builder.HasIndex(x => x.DeliveryId).IsUnique().HasDatabaseName("ux_webhook_outbox_delivery_id");
        builder.HasIndex(x => new { x.Status, x.NextAttemptAtUtc }).HasDatabaseName("ix_webhook_outbox_status_next_attempt");
        builder.HasIndex(x => x.LedgerId).HasDatabaseName("ix_webhook_outbox_ledger_id");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<WebhookOutboxMessage> builder) =>
        builder.Ignore(x => x.DomainEvents);
}