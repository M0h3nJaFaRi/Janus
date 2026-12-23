using Janus.Domain.Models.Core.Aggregate.Ledgers;
using Janus.Domain.Models.Core.Aggregate.PlatformSync;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class LedgerSyncCursorConfiguration : IEntityTypeConfiguration<LedgerSyncCursor>
{
    public void Configure(EntityTypeBuilder<LedgerSyncCursor> builder)
    {
        var order = 0;
        builder.ToTable("ledger_sync_cursor");

        builder.HasKey(x => x.LedgerId).HasName("pk_ledger_sync_cursor");

        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(++order)
            .HasColumnType("binary(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.NextSeq)
            .HasColumnName("next_seq")
            .HasColumnOrder(++order)
            .IsRequired()
            .HasColumnType("bigint unsigned");

        builder.HasOne<Ledger>()
            .WithMany()
            .HasForeignKey(x => x.LedgerId)
            .HasConstraintName("fk_ledger_sync_cursor_ledger_id")
            .OnDelete(DeleteBehavior.Restrict);
    }
}