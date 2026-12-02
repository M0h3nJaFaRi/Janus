using Janus.Domain.Models.Core.Aggregate.Accounts;
using Janus.Domain.Models.Core.Aggregate.Ledgers;
using Janus.Infrastructure.Persistence.EF.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    private const string Table = "account";

    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.ToTable(Table);

        builder.HasKey(x => x.Id).HasName(JanusDbNaming.PrimaryKey(Table));
        builder.Property(x => x.Id).AsUuidBinary();
        builder.Property(x => x.LedgerId).AsUuidBinary();
        builder.Property(x => x.Code).HasMaxLength(JanusColumnLengths.AccountCode);
        builder.Property(x => x.Name).HasMaxLength(JanusColumnLengths.AccountName).IsRequired();
        builder.Property(x => x.Type).AsUnsignedEnumColumn();
        builder.Property(x => x.CurrencyCode)
               .HasMaxLength(JanusColumnLengths.CurrencyCode)
               .IsRequired()
               .HasColumnType("char(3)");
        builder.Property(x => x.IsSystem).HasColumnType("bit(1)");
        builder.Property(x => x.ParentAccountId).AsNullableUuidBinary();

        LedgerConfiguration.ConfigureAuditableColumns(builder);

        builder.HasIndex(x => new { x.LedgerId, x.Code })
               .IsUnique()
               .HasDatabaseName(JanusDbNaming.UniqueIndex(Table, "ledger_id", "code"));

        builder.HasIndex(x => x.ParentAccountId)
               .HasDatabaseName(JanusDbNaming.Index(Table, "parent_account_id"));

        builder.HasOne<Ledger>()
               .WithMany()
               .HasForeignKey(x => x.LedgerId)
               .HasConstraintName(JanusDbNaming.ForeignKey(Table, "ledger_id"))
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Account>()
               .WithMany()
               .HasForeignKey(x => x.ParentAccountId)
               .HasConstraintName(JanusDbNaming.ForeignKey(Table, "parent_account_id"))
               .OnDelete(DeleteBehavior.Restrict);

        builder.Ignore(x => x.DomainEvents);
    }
}