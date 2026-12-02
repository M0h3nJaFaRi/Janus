using Janus.Domain.Models.Core.Aggregate.Ledgers;
using Janus.Domain.Models.Core.Aggregate.PlatformLogging.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

/// <summary>
/// Change log is not <see cref="Common.Domain.Core.Entity{TId}"/>; configuration is explicit (no <see cref="JanusConfiguration{TEntity,TKey}"/>).
/// </summary>
internal sealed class ChangeLogConfiguration : IEntityTypeConfiguration<ChangeLog>
{
    public void Configure(EntityTypeBuilder<ChangeLog> builder)
    {
        var order = 0;

        builder.ToTable("change_log");

        builder.HasKey(x => new { x.LedgerId, x.Seq })
               .HasName("pk_change_log");

        builder.Property(x => x.LedgerId)
               .HasColumnName("ledger_id")
               .HasColumnOrder(++order)
               .IsRequired()
               .HasColumnType("binary(16)")
               .HasComment("Ledger whose sequence is advanced.")
               .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.Seq)
               .HasColumnName("seq")
               .HasColumnOrder(++order)
               .IsRequired()
               .HasColumnType("bigint unsigned")
               .HasComment("Monotonic sequence number within ledger.");

        builder.Property(x => x.ChangeId)
               .HasColumnName("change_id")
               .HasColumnOrder(++order)
               .IsRequired()
               .HasColumnType("binary(16)")
               .HasComment("Unique id for this change event (UUIDv7).")
               .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.EntityType)
               .HasColumnName("entity_type")
               .HasColumnOrder(++order)
               .HasMaxLength(100)
               .IsRequired()
               .HasColumnType("varchar(100)")
               .HasComment("Logical type name of the affected entity.");

        builder.Property(x => x.EntityId)
               .HasColumnName("entity_id")
               .HasColumnOrder(++order)
               .IsRequired()
               .HasColumnType("binary(16)")
               .HasComment("Identifier of the affected entity.")
               .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.Operation)
               .HasColumnName("operation")
               .HasColumnOrder(++order)
               .HasMaxLength(20)
               .IsRequired()
               .HasColumnType("varchar(20)")
               .HasComment("Sync operation verb (upsert or delete).");

        builder.Property(x => x.OccurredAt)
               .HasColumnName("occurred_at")
               .HasColumnOrder(++order)
               .IsRequired()
               .HasColumnType("datetime(6)")
               .HasComment("UTC time when the change occurred.");

        builder.Property(x => x.AuditLogId)
               .HasColumnName("audit_log_id")
               .HasColumnOrder(++order)
               .IsRequired(false)
               .HasColumnType("binary(16)")
               .HasComment("Optional link to a related audit_log row.")
               .HasConversion(
                   g => g.HasValue ? g.Value.ToByteArray() : null!,
                   b => b == null ? null : new Guid(b));

        builder.HasOne<Ledger>()
               .WithMany()
               .HasForeignKey(x => x.LedgerId)
               .HasConstraintName("fk_change_log_ledger_id")
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<AuditLog>()
               .WithMany()
               .HasForeignKey(x => x.AuditLogId)
               .HasConstraintName("fk_change_log_audit_log_id")
               .OnDelete(DeleteBehavior.SetNull);
    }
}