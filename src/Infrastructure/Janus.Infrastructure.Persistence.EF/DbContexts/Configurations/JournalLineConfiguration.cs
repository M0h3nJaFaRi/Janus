using Janus.Domain.Models.Core.Aggregate.Accounts;
using Janus.Domain.Models.Core.Aggregate.JournalEntries;
using Janus.Domain.Models.Core.Aggregate.JournalEntries.Entities;
using Janus.Domain.Models.Core.Aggregate.Ledgers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class JournalLineConfiguration : IEntityTypeConfiguration<JournalLine>
{
    public void Configure(EntityTypeBuilder<JournalLine> builder)
    {
        builder.ToTable("journal_line");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id);
        builder.Property(x => x.LedgerId);
        builder.Property(x => x.JournalEntryId);
        builder.Property(x => x.AccountId);
        builder.Property(x => x.SignedAmount)
               .HasColumnName("amount")
               .HasColumnType("decimal(28,8)");
        builder.Property(x => x.CurrencyCode).HasMaxLength(3).IsRequired().HasColumnType("char(3)");
        builder.Property(x => x.FunctionalAmount).HasColumnType("decimal(28,8)");
        builder.Property(x => x.ExchangeRate).HasColumnType("decimal(28,8)");
        builder.Property(x => x.Memo).HasMaxLength(500);

        LedgerConfiguration.ConfigureAuditableColumns(builder);

        builder.HasIndex(x => x.JournalEntryId);
        builder.HasIndex(x => new { x.LedgerId, x.AccountId });

        builder.HasOne<Ledger>()
               .WithMany()
               .HasForeignKey(x => x.LedgerId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Account>()
               .WithMany()
               .HasForeignKey(x => x.AccountId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}