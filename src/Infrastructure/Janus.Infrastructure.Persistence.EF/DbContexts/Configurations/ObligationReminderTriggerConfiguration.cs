using Janus.Domain.Models.Core.Aggregate.ObligationReminders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class ObligationReminderTriggerConfiguration : JanusConfiguration<ObligationReminderTrigger, Guid>
{
    protected override string GetTableName() => "obligation_reminder_trigger";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<ObligationReminderTrigger> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_obligation_reminder_trigger");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<ObligationReminderTrigger> builder, ColumnOrder order)
    {
        builder.Property(x => x.ScheduleId)
            .HasColumnName("schedule_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.ObligationId)
            .HasColumnName("obligation_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.StageId)
            .HasColumnName("stage_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.DueAnchorId)
            .HasColumnName("due_anchor_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.DueOn)
            .HasColumnName("due_on")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DATE");

        builder.Property(x => x.DaysBeforeDue)
            .HasColumnName("days_before_due")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("INT");

        builder.Property(x => x.Channel)
            .HasColumnName("channel")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("TINYINT UNSIGNED");

        builder.Property(x => x.FireAtUtc)
            .HasColumnName("fire_at_utc")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("datetime(6)");

        builder.Property(x => x.DedupKey)
            .HasColumnName("dedup_key")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasMaxLength(128)
            .HasColumnType("varchar(128)");

        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("TINYINT UNSIGNED");

        builder.Property(x => x.NotificationOutboxId)
            .HasColumnName("notification_outbox_id")
            .HasColumnOrder(order.Next())
            .HasColumnType("BINARY(16)")
            .HasConversion(
                g => g.HasValue ? g.Value.ToByteArray() : null,
                b => b == null ? null : new Guid(b));
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<ObligationReminderTrigger> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<ObligationReminderTrigger> builder) { }

    protected override void ConfigureIndexes(EntityTypeBuilder<ObligationReminderTrigger> builder)
    {
        builder.HasIndex(x => x.DedupKey).IsUnique().HasDatabaseName("ux_obligation_reminder_trigger_dedup_key");
        builder.HasIndex(x => new { x.Status, x.FireAtUtc }).HasDatabaseName("ix_obligation_reminder_trigger_status_fire");
        builder.HasIndex(x => new { x.LedgerId, x.ScheduleId }).HasDatabaseName("ix_obligation_reminder_trigger_schedule");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<ObligationReminderTrigger> builder) =>
        builder.Ignore(x => x.DomainEvents);
}