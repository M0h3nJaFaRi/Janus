using Janus.Domain.Models.Core.Aggregate.Ledgers;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Entities;
using Janus.Domain.Models.Core.Aggregate.Users;
using Janus.Infrastructure.Persistence.EF.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class LedgerMemberConfiguration : IEntityTypeConfiguration<LedgerMember>
{
    public void Configure(EntityTypeBuilder<LedgerMember> builder)
    {
        builder.ToTable("ledger_member");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id);
        builder.Property(x => x.LedgerId);
        builder.Property(x => x.UserId);

        builder.Property(x => x.Role).HasColumnType("tinyint unsigned");

        LedgerConfiguration.ConfigureAuditableColumns(builder);

        builder.HasIndex(x => new { x.LedgerId, x.UserId }).IsUnique();

        builder.HasOne<Ledger>()
               .WithMany()
               .HasForeignKey(x => x.LedgerId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<User>()
               .WithMany()
               .HasForeignKey(x => x.UserId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}