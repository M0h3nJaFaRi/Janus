using Janus.Domain.Models.Core.Aggregate.JournalEntries;
using Janus.Domain.Models.Core.Aggregate.JournalEntries.Entities;
using Janus.Domain.Models.Core.Aggregate.Ledgers;
using Janus.Infrastructure.Persistence.EF.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class JournalEntryConfiguration : IEntityTypeConfiguration<JournalEntry>
{
    public void Configure(EntityTypeBuilder<JournalEntry> builder)
    {
        builder.ToTable("journal_entry");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id);
        builder.Property(x => x.LedgerId);
        builder.Property(x => x.Status).HasColumnType("tinyint unsigned");
        builder.Property(x => x.OccurredOn).HasColumnType("date");
        builder.Property(x => x.PostedAt).AsUtcDateTimeNullable();
        builder.Property(x => x.Memo).HasMaxLength(500);
        builder.Property(x => x.ReversesEntryId);

        LedgerConfiguration.ConfigureAuditableColumns(builder);

        builder.HasOne<Ledger>()
               .WithMany()
               .HasForeignKey(x => x.LedgerId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<JournalEntry>()
               .WithMany()
               .HasForeignKey(x => x.ReversesEntryId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany<JournalLine>("_lines")
               .WithOne()
               .HasForeignKey(x => x.JournalEntryId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.Ignore(x => x.Lines);
        builder.Ignore(x => x.DomainEvents);
    }
}