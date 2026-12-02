using Janus.Domain.Models.Core.Aggregate.Ledgers;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Entities;
using Janus.Domain.Models.Core.Aggregate.Users;
using Janus.Infrastructure.Persistence.EF.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class LedgerMemberConfiguration : IEntityTypeConfiguration<LedgerMember>
{
    private const string Table = "ledger_member";

    public void Configure(EntityTypeBuilder<LedgerMember> builder)
    {
        builder.ToTable(Table);

        builder.HasKey(x => x.Id).HasName(JanusDbNaming.PrimaryKey(Table));
        builder.Property(x => x.Id).AsUuidBinary();
        builder.Property(x => x.LedgerId).AsUuidBinary();
        builder.Property(x => x.UserId).AsUuidBinary();
        builder.Property(x => x.Role).AsUnsignedEnumColumn();

        LedgerConfiguration.ConfigureAuditableColumns(builder);

        builder.HasIndex(x => new { x.LedgerId, x.UserId })
               .IsUnique()
               .HasDatabaseName(JanusDbNaming.UniqueIndex(Table, "ledger_id", "user_id"));

        builder.HasIndex(x => x.UserId)
               .HasDatabaseName(JanusDbNaming.Index(Table, "user_id"));

        builder.HasOne<Ledger>()
               .WithMany()
               .HasForeignKey(x => x.LedgerId)
               .HasConstraintName(JanusDbNaming.ForeignKey(Table, "ledger_id"))
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<User>()
               .WithMany()
               .HasForeignKey(x => x.UserId)
               .HasConstraintName(JanusDbNaming.ForeignKey(Table, "user_id"))
               .OnDelete(DeleteBehavior.Restrict);
    }
}