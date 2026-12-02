using Janus.Domain.Models.Core.Aggregate.Ledgers;
using Janus.Domain.Models.Core.Aggregate.PlatformLogging.Entities;
using Janus.Infrastructure.Persistence.EF.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class ChangeLogConfiguration : IEntityTypeConfiguration<ChangeLog>
{
    private const string Table = "change_log";

    public void Configure(EntityTypeBuilder<ChangeLog> builder)
    {
        builder.ToTable(Table);

        builder.HasKey(x => new { x.LedgerId, x.Seq })
               .HasName(JanusDbNaming.PrimaryKey(Table));

        builder.Property(x => x.LedgerId).AsUuidBinary();
        builder.Property(x => x.Seq).HasColumnType("bigint unsigned");
        builder.Property(x => x.ChangeId).HasColumnName("change_id").AsUuidBinary();
        builder.Property(x => x.EntityId).AsUuidBinary();
        builder.Property(x => x.AuditLogId).AsNullableUuidBinary();

        builder.Property(x => x.EntityType).HasMaxLength(JanusColumnLengths.EntityType).IsRequired();
        builder.Property(x => x.Operation).HasMaxLength(JanusColumnLengths.ChangeOperation).IsRequired();
        builder.Property(x => x.OccurredAt).AsUtcDateTime();

        builder.HasOne<Ledger>()
               .WithMany()
               .HasForeignKey(x => x.LedgerId)
               .HasConstraintName(JanusDbNaming.ForeignKey(Table, "ledger_id"))
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<AuditLog>()
               .WithMany()
               .HasForeignKey(x => x.AuditLogId)
               .HasConstraintName(JanusDbNaming.ForeignKey(Table, "audit_log_id"))
               .OnDelete(DeleteBehavior.SetNull);
    }
}