using Janus.Domain.Models.Core.Aggregate.Ingestion;
using Janus.Domain.Models.Core.Aggregate.Ingestion.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class ReconciliationSessionConfiguration : JanusConfiguration<ReconciliationSession, Guid>
{
    protected override string GetTableName() => "reconciliation_session";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<ReconciliationSession> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_reconciliation_session");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<ReconciliationSession> builder, ColumnOrder order)
    {
        builder.Property(x => x.LiquidAccountId)
            .HasColumnName("liquid_account_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("bigint unsigned");

        builder.Property(x => x.StatementEndingOn)
            .HasColumnName("statement_ending_on")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DATE");

        builder.Property(x => x.StatementEndingBalance)
            .HasColumnName("statement_ending_balance")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("DECIMAL(28,8)");

        builder.Property(x => x.CurrencyCode)
            .HasColumnName("currency_code")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasMaxLength(3)
            .HasColumnType("char(3)");

        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("TINYINT UNSIGNED")
            .HasComment("Session status (ref: ReconciliationSessionStatus).");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<ReconciliationSession> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasComment("Owning ledger.")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<ReconciliationSession> builder)
    {
        builder.HasMany<ReconciliationSessionLine>("_lines")
            .WithOne()
            .HasForeignKey(x => x.SessionId)
            .HasConstraintName("fk_reconciliation_session_line_session_id")
            .OnDelete(DeleteBehavior.Cascade);
    }

    protected override void ConfigureIndexes(EntityTypeBuilder<ReconciliationSession> builder)
    {
        builder.HasIndex(x => new { x.LedgerId, x.LiquidAccountId, x.StatementEndingOn })
            .HasDatabaseName("ix_reconciliation_session_ledger_account_ending_on");

        builder.HasIndex(x => new { x.LedgerId, x.Status })
            .HasDatabaseName("ix_reconciliation_session_ledger_status");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<ReconciliationSession> builder)
    {
        builder.Ignore(x => x.Lines);
        builder.Ignore(x => x.DomainEvents);
    }
}