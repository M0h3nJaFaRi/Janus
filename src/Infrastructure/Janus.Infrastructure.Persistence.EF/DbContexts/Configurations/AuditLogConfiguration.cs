using Janus.Domain.Models.Core.Aggregate.PlatformLogging.Entities;
using Janus.Infrastructure.Persistence.EF.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.ToTable("audit_log");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.EntityType).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Action).HasMaxLength(50).IsRequired();
        builder.Property(x => x.CorrelationId).HasMaxLength(36);
        builder.Property(x => x.OccurredAt).AsUtcDateTime();
        builder.Property(x => x.PayloadJson).HasColumnType("longtext").IsRequired();

        builder.HasIndex(x => new { x.LedgerId, x.OccurredAt });
    }
}