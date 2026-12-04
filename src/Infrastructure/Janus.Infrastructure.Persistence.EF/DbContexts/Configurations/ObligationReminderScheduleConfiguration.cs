using Janus.Domain.Models.Core.Aggregate.ObligationReminders;
using Janus.Domain.Models.Core.Aggregate.ObligationReminders.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class ObligationReminderScheduleConfiguration : JanusConfiguration<ObligationReminderSchedule, Guid>
{
    protected override string GetTableName() => "obligation_reminder_schedule";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<ObligationReminderSchedule> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_obligation_reminder_schedule");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<ObligationReminderSchedule> builder, ColumnOrder order)
    {
        builder.Property(x => x.ObligationId)
            .HasColumnName("obligation_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.IsEnabled)
            .HasColumnName("is_enabled")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("TINYINT(1)");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<ObligationReminderSchedule> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<ObligationReminderSchedule> builder)
    {
        builder.HasMany<ObligationReminderStage>("_stages")
            .WithOne()
            .HasForeignKey(x => x.ScheduleId)
            .HasConstraintName("fk_obligation_reminder_stage_schedule_id")
            .OnDelete(DeleteBehavior.Cascade);
    }

    protected override void ConfigureIndexes(EntityTypeBuilder<ObligationReminderSchedule> builder)
    {
        builder.HasIndex(x => x.LedgerId).HasDatabaseName("ix_obligation_reminder_schedule_ledger_id");
        builder.HasIndex(x => new { x.LedgerId, x.ObligationId }).IsUnique().HasDatabaseName("ux_obligation_reminder_schedule_obligation");
        builder.HasIndex(x => x.IsEnabled).HasDatabaseName("ix_obligation_reminder_schedule_enabled");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<ObligationReminderSchedule> builder)
    {
        builder.Ignore(x => x.Stages);
        builder.Ignore(x => x.DomainEvents);
    }
}