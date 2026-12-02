using Janus.Domain.Models.Core.Aggregate.Ledgers;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Entities;
using Janus.Domain.Models.Core.Aggregate.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class LedgerMemberConfiguration : JanusConfiguration<LedgerMember, Guid>
{
    protected override string GetTableName() => "ledger_member";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<LedgerMember> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id)
               .HasName("pk_ledger_member");

        builder.Property(x => x.Id)
               .HasColumnName("id")
               .HasColumnOrder(order.Next())
               .HasComment("Primary key.")
               .HasColumnType("binary(16)")
               .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<LedgerMember> builder, ColumnOrder order)
    {
        builder.Property(x => x.Role)
               .HasColumnName("role")
               .HasColumnOrder(order.Next())
               .IsRequired()
               .HasColumnType("tinyint unsigned")
               .HasComment("Effective role for authorization within the ledger.");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<LedgerMember> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
               .HasColumnName("ledger_id")
               .HasColumnOrder(order.Next())
               .IsRequired()
               .HasColumnType("binary(16)")
               .HasComment("Ledger this membership belongs to.")
               .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.UserId)
               .HasColumnName("user_id")
               .HasColumnOrder(order.Next())
               .IsRequired()
               .HasColumnType("binary(16)")
               .HasComment("Platform user that is a member.")
               .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<LedgerMember> builder)
    {
        builder.HasOne<Ledger>()
               .WithMany()
               .HasForeignKey(x => x.LedgerId)
               .HasConstraintName("fk_ledger_member_ledger_id")
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<User>()
               .WithMany()
               .HasForeignKey(x => x.UserId)
               .HasConstraintName("fk_ledger_member_user_id")
               .OnDelete(DeleteBehavior.Restrict);
    }

    protected override void ConfigureIndexes(EntityTypeBuilder<LedgerMember> builder)
    {
        builder.HasIndex(x => new { x.LedgerId, x.UserId })
               .IsUnique()
               .HasDatabaseName("ux_ledger_member_ledger_id_user_id");

        builder.HasIndex(x => x.UserId)
               .HasDatabaseName("ix_ledger_member_user_id");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<LedgerMember> builder)
    {
        builder.Ignore(x => x.DomainEvents);
    }
}