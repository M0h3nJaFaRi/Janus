using Janus.Domain.Models.Core.Aggregate.JournalEntries;
using Janus.Domain.Models.Core.Aggregate.JournalEntries.Entities;
using Janus.Domain.Models.Core.Aggregate.Ledgers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class JournalEntryConfiguration : JanusConfiguration<JournalEntry, Guid>
{
    protected override string GetTableName() => "journal_entry";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<JournalEntry> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id)
               .HasName("pk_journal_entry");

        builder.Property(x => x.Id)
               .HasColumnName("id")
               .HasColumnOrder(order.Next())
               .HasComment("Primary key.")
               .HasColumnType("binary(16)")
               .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<JournalEntry> builder, ColumnOrder order)
    {
        builder.Property(x => x.Status)
               .HasColumnName("status")
               .HasColumnOrder(order.Next())
               .IsRequired()
               .HasColumnType("tinyint unsigned")
               .HasComment("Draft or posted lifecycle.");

        builder.Property(x => x.OccurredOn)
               .HasColumnName("occurred_on")
               .HasColumnOrder(order.Next())
               .IsRequired()
               .HasColumnType("date")
               .HasComment("Civil business date of the economic event.");

        builder.Property(x => x.PostedAt)
               .HasColumnName("posted_at")
               .HasColumnOrder(order.Next())
               .IsRequired(false)
               .HasColumnType("datetime(6)")
               .HasComment("UTC instant when the entry was posted; null while draft.");

        builder.Property(x => x.Memo)
               .HasColumnName("memo")
               .HasColumnOrder(order.Next())
               .HasMaxLength(500)
               .IsRequired(false)
               .HasColumnType("varchar(500)")
               .HasComment("Optional header memo.");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<JournalEntry> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
               .HasColumnName("ledger_id")
               .HasColumnOrder(order.Next())
               .IsRequired()
               .HasColumnType("binary(16)")
               .HasComment("Ledger that owns this entry.")
               .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.ReversesEntryId)
               .HasColumnName("reverses_entry_id")
               .HasColumnOrder(order.Next())
               .IsRequired(false)
               .HasColumnType("binary(16)")
               .HasComment("When set, this posted entry reverses the referenced entry.")
               .HasConversion(
                   g => g.HasValue ? g.Value.ToByteArray() : null!,
                   b => b == null ? null : new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<JournalEntry> builder)
    {
        builder.HasOne<Ledger>()
               .WithMany()
               .HasForeignKey(x => x.LedgerId)
               .HasConstraintName("fk_journal_entry_ledger_id")
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<JournalEntry>()
               .WithMany()
               .HasForeignKey(x => x.ReversesEntryId)
               .HasConstraintName("fk_journal_entry_reverses_entry_id")
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany<JournalLine>("_lines")
               .WithOne()
               .HasForeignKey(x => x.JournalEntryId)
               .HasConstraintName("fk_journal_line_journal_entry_id")
               .OnDelete(DeleteBehavior.Cascade);
    }

    protected override void ConfigureIndexes(EntityTypeBuilder<JournalEntry> builder)
    {
        builder.HasIndex(x => x.LedgerId)
               .HasDatabaseName("ix_journal_entry_ledger_id");

        builder.HasIndex(x => x.ReversesEntryId)
               .HasDatabaseName("ix_journal_entry_reverses_entry_id");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<JournalEntry> builder)
    {
        builder.Ignore(x => x.Lines);
        builder.Ignore(x => x.DomainEvents);
    }
}