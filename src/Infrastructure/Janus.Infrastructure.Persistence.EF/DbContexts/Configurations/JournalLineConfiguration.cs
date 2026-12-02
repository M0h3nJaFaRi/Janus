using Janus.Domain.Models.Core.Aggregate.Accounts;
using Janus.Domain.Models.Core.Aggregate.JournalEntries;
using Janus.Domain.Models.Core.Aggregate.JournalEntries.Entities;
using Janus.Domain.Models.Core.Aggregate.Ledgers;
using Janus.Infrastructure.Persistence.EF.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class JournalLineConfiguration : IEntityTypeConfiguration<JournalLine>
{
    private const string Table = "journal_line";

    public void Configure(EntityTypeBuilder<JournalLine> builder)
    {
        builder.ToTable(Table);

        builder.HasKey(x => x.Id).HasName(JanusDbNaming.PrimaryKey(Table));
        builder.Property(x => x.Id).AsUuidBinary();
        builder.Property(x => x.LedgerId).AsUuidBinary();
        builder.Property(x => x.JournalEntryId).AsUuidBinary();
        builder.Property(x => x.AccountId).AsUuidBinary();
        builder.Property(x => x.SignedAmount)
               .HasColumnName("amount")
               .HasColumnType("decimal(28,8)");
        builder.Property(x => x.CurrencyCode)
               .HasMaxLength(JanusColumnLengths.CurrencyCode)
               .IsRequired()
               .HasColumnType("char(3)");
        builder.Property(x => x.FunctionalAmount).HasColumnType("decimal(28,8)");
        builder.Property(x => x.ExchangeRate).HasColumnType("decimal(28,8)");
        builder.Property(x => x.Memo).HasMaxLength(JanusColumnLengths.PersianText);

        LedgerConfiguration.ConfigureAuditableColumns(builder);

        builder.HasIndex(x => x.AccountId)
               .HasDatabaseName(JanusDbNaming.Index(Table, "account_id"));

        builder.HasIndex(x => x.JournalEntryId)
               .HasDatabaseName(JanusDbNaming.Index(Table, "journal_entry_id"));

        builder.HasIndex(x => new { x.LedgerId, x.AccountId })
               .HasDatabaseName(JanusDbNaming.Index(Table, "ledger_id", "account_id"));

        builder.HasOne<Ledger>()
               .WithMany()
               .HasForeignKey(x => x.LedgerId)
               .HasConstraintName(JanusDbNaming.ForeignKey(Table, "ledger_id"))
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Account>()
               .WithMany()
               .HasForeignKey(x => x.AccountId)
               .HasConstraintName(JanusDbNaming.ForeignKey(Table, "account_id"))
               .OnDelete(DeleteBehavior.Restrict);
    }
}