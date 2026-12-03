using Janus.Domain.Models.Core.Aggregate.LedgerLiabilityProfiles;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class LedgerLiabilityProfileConfiguration : JanusConfiguration<LedgerLiabilityProfile, Guid>
{
    protected override string GetTableName() => "ledger_liability_profile";

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<LedgerLiabilityProfile> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id).HasName("pk_ledger_liability_profile");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnOrder(order.Next())
            .HasComment("Primary key.")
            .HasColumnType("BINARY(16)")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<LedgerLiabilityProfile> builder, ColumnOrder order)
    {
        builder.Property(x => x.AccountId)
            .HasColumnName("account_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BIGINT UNSIGNED")
            .HasComment("Linked liability account.");

        builder.Property(x => x.Kind)
            .HasColumnName("kind")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("TINYINT UNSIGNED")
            .HasComment("Credit card vs BNPL (ref: LiabilityAccountKind).");

        builder.Property(x => x.PaymentReserveEnvelopeId)
            .HasColumnName("payment_reserve_envelope_id")
            .HasColumnOrder(order.Next())
            .IsRequired(false)
            .HasColumnType("BINARY(16)")
            .HasComment("Envelope receiving automatic payment reserve.")
            .HasConversion(
                g => g.HasValue ? g.Value.ToByteArray() : null,
                b => b == null ? null : new Guid(b));

        builder.Property(x => x.FeesInterestCategoryId)
            .HasColumnName("fees_interest_category_id")
            .HasColumnOrder(order.Next())
            .IsRequired(false)
            .HasColumnType("BINARY(16)")
            .HasComment("Category for fees and interest splits.")
            .HasConversion(
                g => g.HasValue ? g.Value.ToByteArray() : null,
                b => b == null ? null : new Guid(b));
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<LedgerLiabilityProfile> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
            .HasColumnName("ledger_id")
            .HasColumnOrder(order.Next())
            .IsRequired()
            .HasColumnType("BINARY(16)")
            .HasComment("Owning ledger.")
            .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<LedgerLiabilityProfile> builder) { }

    protected override void ConfigureIndexes(EntityTypeBuilder<LedgerLiabilityProfile> builder)
    {
        builder.HasIndex(x => new { x.LedgerId, x.AccountId })
            .IsUnique()
            .HasDatabaseName("ux_ledger_liability_profile_ledger_account");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<LedgerLiabilityProfile> builder) =>
        builder.Ignore(x => x.DomainEvents);
}