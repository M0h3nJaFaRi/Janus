using Janus.Domain.Models.Core.Aggregate.Accounts;
using Janus.Domain.Models.Core.Aggregate.Ledgers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.ToTable("account");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id);
        builder.Property(x => x.LedgerId);
        builder.Property(x => x.Code).HasMaxLength(50);
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Type).HasColumnType("tinyint unsigned");
        builder.Property(x => x.CurrencyCode).HasMaxLength(3).IsRequired().HasColumnType("char(3)");
        builder.Property(x => x.IsSystem).HasColumnType("bit(1)");
        builder.Property(x => x.ParentAccountId);

        LedgerConfiguration.ConfigureAuditableColumns(builder);

        builder.HasIndex(x => new { x.LedgerId, x.Code }).IsUnique();

        builder.HasOne<Ledger>()
               .WithMany()
               .HasForeignKey(x => x.LedgerId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Account>()
               .WithMany()
               .HasForeignKey(x => x.ParentAccountId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.Ignore(x => x.DomainEvents);
    }
}