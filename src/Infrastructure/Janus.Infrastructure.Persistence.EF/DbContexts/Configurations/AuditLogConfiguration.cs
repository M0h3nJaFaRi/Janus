using Janus.Domain.Models.Core.Aggregate.Ledgers;
using Janus.Domain.Models.Core.Aggregate.PlatformLogging.Entities;
using Janus.Domain.Models.Core.Aggregate.Users;
using Janus.Infrastructure.Persistence.EF.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    private const string Table = "audit_log";

    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.ToTable(Table);

        builder.HasKey(x => x.Id).HasName(JanusDbNaming.PrimaryKey(Table));
        builder.Property(x => x.Id).AsUuidBinary();
        builder.Property(x => x.LedgerId).AsUuidBinary();
        builder.Property(x => x.EntityId).AsUuidBinary();
        builder.Property(x => x.ActorUserId).AsNullableUuidBinary();

        builder.Property(x => x.EntityType).HasMaxLength(JanusColumnLengths.EntityType).IsRequired();
        builder.Property(x => x.Action).HasMaxLength(JanusColumnLengths.AuditAction).IsRequired();
        builder.Property(x => x.CorrelationId).HasMaxLength(JanusColumnLengths.CorrelationId);
        builder.Property(x => x.OccurredAt).AsUtcDateTime();
        builder.Property(x => x.PayloadJson).HasColumnType("longtext").IsRequired();

        LedgerConfiguration.ConfigureAuditableColumns(builder);

        builder.HasOne<Ledger>()
               .WithMany()
               .HasForeignKey(x => x.LedgerId)
               .HasConstraintName(JanusDbNaming.ForeignKey(Table, "ledger_id"))
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<User>()
               .WithMany()
               .HasForeignKey(x => x.ActorUserId)
               .HasConstraintName(JanusDbNaming.ForeignKey(Table, "actor_user_id"))
               .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(x => new { x.LedgerId, x.OccurredAt })
               .HasDatabaseName(JanusDbNaming.Index(Table, "ledger_id", "occurred_at"));

        builder.Ignore(x => x.DomainEvents);
    }
}