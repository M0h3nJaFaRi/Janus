using Janus.Domain.Models.Core.Aggregate.BulkEdits;
using Janus.Domain.Models.Core.Aggregate.BulkEdits.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class LedgerBulkEditSessionConfiguration : JanusConfiguration<LedgerBulkEditSession, Guid>
{
    protected override string GetTableName() => "ledger_bulk_edit_session";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<LedgerBulkEditSession> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_ledger_bulk_edit_session");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<LedgerBulkEditSession> builder, ColumnOrder order)
    {
        builder.Property(x => x.IdempotencyId)
            .HasColumnName("idempotency_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasMaxLength(750)
            .HasColumnType("varchar(750)")
            .HasComment("Client idempotency key for the bulk edit command.");

        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("TINYINT UNSIGNED")
            .HasComment("Session status (ref: LedgerBulkEditSessionStatus).");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<LedgerBulkEditSession> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasComment("Owning ledger.")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<LedgerBulkEditSession> builder)
    {
        builder.HasMany<LedgerBulkEditChange>("_changes")
            .WithOne()
            .HasForeignKey(x => x.SessionId)
            .HasConstraintName("fk_ledger_bulk_edit_change_session_id")
            .OnDelete(DeleteBehavior.Cascade);
    }

    protected override void ConfigureIndexes(EntityTypeBuilder<LedgerBulkEditSession> builder)
    {
        builder.HasIndex(x => new { x.LedgerId, x.IdempotencyId })
            .IsUnique()
            .HasDatabaseName("ux_ledger_bulk_edit_session_ledger_id_idempotency_id");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<LedgerBulkEditSession> builder)
    {
        builder.Ignore(x => x.Changes);
        builder.Ignore(x => x.DomainEvents);
    }
}