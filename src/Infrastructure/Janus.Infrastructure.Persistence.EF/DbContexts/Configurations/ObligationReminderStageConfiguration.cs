using Janus.Domain.Models.Core.Aggregate.ObligationReminders.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class ObligationReminderStageConfiguration : JanusConfiguration<ObligationReminderStage, Guid>
{
    protected override string GetTableName() => "obligation_reminder_stage";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<ObligationReminderStage> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_obligation_reminder_stage");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<ObligationReminderStage> builder, ColumnOrder order)
    {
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

        builder.Property(x => x.LocalFireTime)
            .HasColumnName("local_fire_time")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("TIME");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<ObligationReminderStage> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.ScheduleId)
            .HasColumnName("schedule_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<ObligationReminderStage> builder) { }

    protected override void ConfigureIndexes(EntityTypeBuilder<ObligationReminderStage> builder)
    {
        builder.HasIndex(x => x.ScheduleId).HasDatabaseName("ix_obligation_reminder_stage_schedule_id");
        builder.HasIndex(x => new { x.ScheduleId, x.DaysBeforeDue, x.Channel }).IsUnique()
            .HasDatabaseName("ux_obligation_reminder_stage_offset_channel");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<ObligationReminderStage> builder) { }
}