using Janus.Domain.Models.Core.Aggregate.PlatformLogging.Entities;
using Janus.Infrastructure.Persistence.EF.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class ChangeLogConfiguration : IEntityTypeConfiguration<ChangeLog>
{
    public void Configure(EntityTypeBuilder<ChangeLog> builder)
    {
        builder.ToTable("change_log");

        builder.HasKey(x => new { x.LedgerId, x.Seq });

        builder.Property(x => x.LedgerId);
        builder.Property(x => x.Seq).HasColumnType("bigint unsigned");
        builder.Property(x => x.ChangeId).HasColumnName("change_id");
        builder.Property(x => x.EntityId);
        builder.Property(x => x.AuditLogId);

        builder.Property(x => x.EntityType).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Operation).HasMaxLength(20).IsRequired();
        builder.Property(x => x.OccurredAt).AsUtcDateTime();

        builder.HasIndex(x => new { x.LedgerId, x.Seq });
    }
}