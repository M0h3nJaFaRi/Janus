using Janus.Domain.Models.Core.Aggregate.Ledgers;
using Janus.Domain.Models.Core.Aggregate.PlatformLogging.Entities;
using Janus.Domain.Models.Core.Aggregate.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class AuditLogConfiguration : JanusConfiguration<AuditLog, Guid>
{
    protected override string GetTableName() => "audit_log";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<AuditLog> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id)
               .HasName("pk_audit_log");

        builder.Property(x => x.Id)
               .HasColumnName("id")
               .HasColumnOrder(order.Next())
               .HasComment("Primary key.")
               .HasColumnType("binary(16)")
               .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<AuditLog> builder, ColumnOrder order)
    {
        builder.Property(x => x.EntityType)
               .HasColumnName("entity_type")
               .HasColumnOrder(order.Next())
               .HasMaxLength(100)
               .IsRequired()
               .HasColumnType("varchar(100)")
               .HasComment("Logical type name of the affected entity.");

        builder.Property(x => x.EntityId)
               .HasColumnName("entity_id")
               .HasColumnOrder(order.Next())
               .IsRequired()
               .HasColumnType("binary(16)")
               .HasComment("Identifier of the affected entity.")
               .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.Action)
               .HasColumnName("action")
               .HasColumnOrder(order.Next())
               .HasMaxLength(50)
               .IsRequired()
               .HasColumnType("varchar(50)")
               .HasComment("Verb describing the mutation.");

        builder.Property(x => x.OccurredAt)
               .HasColumnName("occurred_at")
               .HasColumnOrder(order.Next())
               .IsRequired()
               .HasColumnType("datetime(6)")
               .HasComment("UTC time when the change occurred.");

        builder.Property(x => x.CorrelationId)
               .HasColumnName("correlation_id")
               .HasColumnOrder(order.Next())
               .HasMaxLength(36)
               .IsRequired(false)
               .HasColumnType("varchar(36)")
               .HasComment("Request or idempotency trace identifier.");

        builder.Property(x => x.PayloadJson)
               .HasColumnName("payload_json")
               .HasColumnOrder(order.Next())
               .IsRequired()
               .HasColumnType("longtext")
               .HasComment("Redacted JSON snapshot of changed fields.");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<AuditLog> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
               .HasColumnName("ledger_id")
               .HasColumnOrder(order.Next())
               .IsRequired()
               .HasColumnType("binary(16)")
               .HasComment("Ledger context of the change.")
               .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.ActorUserId)
               .HasColumnName("actor_user_id")
               .HasColumnOrder(order.Next())
               .IsRequired(false)
               .HasColumnType("binary(16)")
               .HasComment("User who performed the action when known.")
               .HasConversion(
                   g => g.HasValue ? g.Value.ToByteArray() : null!,
                   b => b == null ? null : new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<AuditLog> builder)
    {
        builder.HasOne<Ledger>()
               .WithMany()
               .HasForeignKey(x => x.LedgerId)
               .HasConstraintName("fk_audit_log_ledger_id")
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<User>()
               .WithMany()
               .HasForeignKey(x => x.ActorUserId)
               .HasConstraintName("fk_audit_log_actor_user_id")
               .OnDelete(DeleteBehavior.SetNull);
    }

    protected override void ConfigureIndexes(EntityTypeBuilder<AuditLog> builder)
    {
        builder.HasIndex(x => new { x.LedgerId, x.OccurredAt })
               .HasDatabaseName("ix_audit_log_ledger_id_occurred_at");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<AuditLog> builder)
    {
        builder.Ignore(x => x.DomainEvents);
    }
}