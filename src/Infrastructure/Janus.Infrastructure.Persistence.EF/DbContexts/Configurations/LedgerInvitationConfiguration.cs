using Janus.Domain.Models.Core.Aggregate.Ledgers;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Entities;
using Janus.Domain.Models.Core.Aggregate.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class LedgerInvitationConfiguration : JanusConfiguration<LedgerInvitation, Guid>
{
    protected override string GetTableName() => "ledger_invitation";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<LedgerInvitation> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id)
               .HasName("pk_ledger_invitation");

        builder.Property(x => x.Id)
               .HasColumnName("id")
               .HasColumnOrder(order.Next())
               .HasComment("Primary key (invite token).")
               .HasColumnType("binary(16)")
               .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<LedgerInvitation> builder, ColumnOrder order)
    {
        builder.Property(x => x.InviteeEmail)
               .HasColumnName("invitee_email")
               .HasColumnOrder(order.Next())
               .IsRequired()
               .HasMaxLength(320)
               .HasComment("Normalized invitee email.");

        builder.Property(x => x.Role)
               .HasColumnName("role")
               .HasColumnOrder(order.Next())
               .IsRequired()
               .HasColumnType("tinyint unsigned");

        builder.Property(x => x.Status)
               .HasColumnName("status")
               .HasColumnOrder(order.Next())
               .IsRequired()
               .HasColumnType("tinyint unsigned");

        builder.Property(x => x.ExpiresAtUtc)
               .HasColumnName("expires_at_utc")
               .HasColumnOrder(order.Next())
               .IsRequired()
               .HasComment("Invitation expiry (UTC).");

        builder.Property(x => x.AcceptedAtUtc)
               .HasColumnName("accepted_at_utc")
               .HasColumnOrder(order.Next())
               .HasComment("When the invitation was accepted.");

        builder.Property(x => x.AcceptedByUserId)
               .HasColumnName("accepted_by_user_id")
               .HasColumnOrder(order.Next())
               .HasColumnType("binary(16)")
               .HasConversion(
                   g => g.HasValue ? g.Value.ToByteArray() : null,
                   b => b == null ? null : new Guid(b))
               .HasComment("User that accepted the invite.");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<LedgerInvitation> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
               .HasColumnName("ledger_id")
               .HasColumnOrder(order.Next())
               .IsRequired()
               .HasColumnType("binary(16)")
               .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.InvitedByUserId)
               .HasColumnName("invited_by_user_id")
               .HasColumnOrder(order.Next())
               .IsRequired()
               .HasColumnType("binary(16)")
               .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<LedgerInvitation> builder)
    {
        builder.HasOne<Ledger>()
               .WithMany()
               .HasForeignKey(x => x.LedgerId)
               .HasConstraintName("fk_ledger_invitation_ledger_id")
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<User>()
               .WithMany()
               .HasForeignKey(x => x.InvitedByUserId)
               .HasConstraintName("fk_ledger_invitation_invited_by_user_id")
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<User>()
               .WithMany()
               .HasForeignKey(x => x.AcceptedByUserId)
               .HasConstraintName("fk_ledger_invitation_accepted_by_user_id")
               .OnDelete(DeleteBehavior.Restrict);
    }

    protected override void ConfigureIndexes(EntityTypeBuilder<LedgerInvitation> builder)
    {
        builder.HasIndex(x => new { x.LedgerId, x.InviteeEmail, x.Status })
               .HasDatabaseName("ix_ledger_invitation_ledger_email_status");

        builder.HasIndex(x => new { x.InviteeEmail, x.Status })
               .HasDatabaseName("ix_ledger_invitation_invitee_email_status");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<LedgerInvitation> builder) =>
        builder.Ignore(x => x.DomainEvents);
}