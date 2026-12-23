using Janus.Domain.Models.Core.Aggregate.PlatformWebhooks.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class WebhookDeliveryLogEntryConfiguration : JanusConfiguration<WebhookDeliveryLogEntry, Guid>
{
    protected override string GetTableName() => "webhook_delivery_log";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<WebhookDeliveryLogEntry> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_webhook_delivery_log");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<WebhookDeliveryLogEntry> builder, ColumnOrder order)
    {
        builder.Property(x => x.WebhookOutboxMessageId)
            .HasColumnName("webhook_outbox_message_id")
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

        builder.Property(x => x.AttemptNumber)
            .HasColumnName("attempt_number")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("INT");

        builder.Property(x => x.Succeeded)
            .HasColumnName("succeeded")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("tinyint(1)");

        builder.Property(x => x.HttpStatusCode)
            .HasColumnName("http_status_code")
            .HasColumnOrder(order.Next())
            .HasColumnType("INT");

        builder.Property(x => x.ErrorMessage)
            .HasColumnName("error_message")
            .HasColumnOrder(order.Next())
            .HasMaxLength(WebhookDeliveryLogEntry.MaxErrorLength)
            .HasColumnType($"varchar({WebhookDeliveryLogEntry.MaxErrorLength})");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<WebhookDeliveryLogEntry> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<WebhookDeliveryLogEntry> builder) { }

    protected override void ConfigureIndexes(EntityTypeBuilder<WebhookDeliveryLogEntry> builder)
    {
        builder.HasIndex(x => new { x.LedgerId, x.WebhookOutboxMessageId })
            .HasDatabaseName("ix_webhook_delivery_log_ledger_id_webhook_outbox_message_id");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<WebhookDeliveryLogEntry> builder) { }
}