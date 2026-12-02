using Janus.Domain.Models.Core.Aggregate.JournalEntries;
using Janus.Domain.Models.Core.Aggregate.JournalEntries.Entities;
using Janus.Domain.Models.Core.Aggregate.Ledgers;
using Janus.Infrastructure.Persistence.EF.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class JournalEntryConfiguration : IEntityTypeConfiguration<JournalEntry>
{
    private const string Table = "journal_entry";

    public void Configure(EntityTypeBuilder<JournalEntry> builder)
    {
        builder.ToTable(Table);

        builder.HasKey(x => x.Id).HasName(JanusDbNaming.PrimaryKey(Table));
        builder.Property(x => x.Id).AsUuidBinary();
        builder.Property(x => x.LedgerId).AsUuidBinary();
        builder.Property(x => x.Status).AsUnsignedEnumColumn();
        builder.Property(x => x.OccurredOn).HasColumnType("date");
        builder.Property(x => x.PostedAt).AsUtcDateTimeNullable();
        builder.Property(x => x.Memo).HasMaxLength(JanusColumnLengths.PersianText);
        builder.Property(x => x.ReversesEntryId).AsNullableUuidBinary();

        LedgerConfiguration.ConfigureAuditableColumns(builder);

        builder.HasIndex(x => x.LedgerId)
               .HasDatabaseName(JanusDbNaming.Index(Table, "ledger_id"));

        builder.HasIndex(x => x.ReversesEntryId)
               .HasDatabaseName(JanusDbNaming.Index(Table, "reverses_entry_id"));

        builder.HasOne<Ledger>()
               .WithMany()
               .HasForeignKey(x => x.LedgerId)
               .HasConstraintName(JanusDbNaming.ForeignKey(Table, "ledger_id"))
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<JournalEntry>()
               .WithMany()
               .HasForeignKey(x => x.ReversesEntryId)
               .HasConstraintName(JanusDbNaming.ForeignKey(Table, "reverses_entry_id"))
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany<JournalLine>("_lines")
               .WithOne()
               .HasForeignKey(x => x.JournalEntryId)
               .HasConstraintName(JanusDbNaming.ForeignKey("journal_line", "journal_entry_id"))
               .OnDelete(DeleteBehavior.Cascade);

        builder.Ignore(x => x.Lines);
        builder.Ignore(x => x.DomainEvents);
    }
}