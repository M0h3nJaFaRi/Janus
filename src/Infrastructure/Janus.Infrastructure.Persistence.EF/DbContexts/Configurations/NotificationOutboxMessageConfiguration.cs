using Janus.Domain.Models.Core.Aggregate.PlatformNotifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class NotificationOutboxMessageConfiguration : JanusConfiguration<NotificationOutboxMessage, Guid>
{
    protected override string GetTableName() => "notification_outbox";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<NotificationOutboxMessage> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_notification_outbox");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<NotificationOutboxMessage> builder, ColumnOrder order)
    {
        builder.Property(x => x.DeliveryId)
            .HasColumnName("delivery_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.Channel)
            .HasColumnName("channel")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("TINYINT UNSIGNED");

        builder.Property(x => x.TemplateCode)
            .HasColumnName("template_code")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasMaxLength(64)
            .HasColumnType("varchar(64)");

        builder.Property(x => x.PayloadJson)
            .HasColumnName("payload_json")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasMaxLength(NotificationOutboxMessage.MaxPayloadLength)
            .HasColumnType($"varchar({NotificationOutboxMessage.MaxPayloadLength})");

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
            .HasMaxLength(NotificationOutboxMessage.MaxLastErrorLength)
            .HasColumnType($"varchar({NotificationOutboxMessage.MaxLastErrorLength})");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<NotificationOutboxMessage> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<NotificationOutboxMessage> builder) { }

    protected override void ConfigureIndexes(EntityTypeBuilder<NotificationOutboxMessage> builder)
    {
        builder.HasIndex(x => x.DeliveryId).IsUnique().HasDatabaseName("ux_notification_outbox_delivery_id");
        builder.HasIndex(x => new { x.Status, x.NextAttemptAtUtc }).HasDatabaseName("ix_notification_outbox_status_next_attempt");
        builder.HasIndex(x => x.LedgerId).HasDatabaseName("ix_notification_outbox_ledger_id");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<NotificationOutboxMessage> builder) =>
        builder.Ignore(x => x.DomainEvents);
}