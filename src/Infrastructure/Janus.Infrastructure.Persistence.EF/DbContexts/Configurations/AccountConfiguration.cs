using Janus.Domain.Models.Core.Aggregate.Accounts;
using Janus.Domain.Models.Core.Aggregate.Ledgers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class AccountConfiguration : JanusConfiguration<Account, ulong>
{
    protected override string GetTableName() => nameof(Account).ToLowerInvariant();

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<Account> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id)
               .HasName($"pk_{nameof(Account).ToLowerInvariant()}");

        builder.Property(x => x.Id)
               .HasColumnName(nameof(Account.Id).ToLowerInvariant())
               .HasColumnOrder(order.Next())
               .HasComment("Primary key.")
               .HasColumnType("BIGINT UNSIGNED")
               .ValueGeneratedOnAdd();
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<Account> builder, ColumnOrder order)
    {
        builder.Property(x => x.Name)
               .HasColumnName(nameof(Account.Name).ToLowerInvariant())
               .HasColumnOrder(order.Next())
               .HasMaxLength(128)
               .IsRequired()
               .HasColumnType("varchar(128)")
               .HasComment("Account Name Properties.");

        builder.Property(x => x.Code)
               .HasColumnName(nameof(Account.Code).ToLowerInvariant())
               .HasColumnOrder(order.Next())
               .HasMaxLength(64)
               .IsRequired(false)
               .HasColumnType("varchar(64)")
               .HasComment("Account Code Properties.");

        builder.Property(x => x.Type)
               .HasColumnName(nameof(Account.Type).ToLowerInvariant())
               .HasColumnOrder(order.Next())
               .IsRequired()
               .HasColumnType("TINYINT UNSIGNED")
               .HasComment("Account Type Properties (ref: AccountType Enum).");

        builder.Property(x => x.CurrencyCode)
               .HasColumnName("currency_code")
               .HasColumnOrder(order.Next())
               .HasMaxLength(3)
               .IsRequired()
               .HasColumnType("char(3)")
               .HasComment("Functional currency for postings.");

        builder.Property(x => x.IsSystem)
               .HasColumnName("is_system")
               .HasColumnOrder(order.Next())
               .IsRequired()
               .HasColumnType("bit(1)")
               .HasComment("System-managed account when true.");

        builder.Property(x => x.LiquidKind)
               .HasColumnName("liquid_kind")
               .HasColumnOrder(order.Next())
               .IsRequired(false)
               .HasColumnType("tinyint unsigned")
               .HasComment("LED-01 classification when asset account is user liquid.");

        builder.Property(x => x.LiabilityKind)
               .HasColumnName("liability_kind")
               .HasColumnOrder(order.Next())
               .IsRequired(false)
               .HasColumnType("tinyint unsigned")
               .HasComment("LED-12 classification when liability account is credit/BNPL.");

        builder.Property(x => x.BudgetParticipation)
               .HasColumnName("budget_participation")
               .HasColumnOrder(order.Next())
               .IsRequired(false)
               .HasColumnType("tinyint unsigned")
               .HasComment("LED-11 on/off budget for asset accounts (ref: BudgetParticipation).");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<Account> builder, ColumnOrder order)
    {
        builder.Property(x => x.LedgerId)
               .HasColumnName("ledger_id")
               .HasColumnOrder(order.Next())
               .IsRequired()
               .HasColumnType("BINARY(16)")
               .HasComment("Foreign Key Ledger Table")
               .HasConversion(g => g.ToByteArray(), b => new Guid(b));

        builder.Property(x => x.ParentId)
               .HasColumnName("parent_id")
               .HasColumnOrder(order.Next())
               .IsRequired(false)
               .HasColumnType("BIGINT UNSIGNED")
               .HasComment("Foreign Key Parent Account");
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<Account> builder)
    {
        builder.HasOne(x => x.Ledger)
               .WithMany()
               .HasForeignKey(x => x.LedgerId)
               .HasConstraintName($"fk_{nameof(Account).ToLowerInvariant()}_ledger_id")
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Parent)
               .WithMany()
               .HasForeignKey(x => x.ParentId)
               .HasConstraintName($"fk_{nameof(Account).ToLowerInvariant()}_parent_id")
               .OnDelete(DeleteBehavior.Restrict);
    }

    protected override void ConfigureIndexes(EntityTypeBuilder<Account> builder)
    {
        builder.HasIndex(x => new { x.LedgerId, x.Code })
               .IsUnique()
               .HasDatabaseName($"ux_{nameof(Account).ToLowerInvariant()}_ledger_id_code");

        builder.HasIndex(x => x.ParentId)
               .HasDatabaseName($"ix_{nameof(Account).ToLowerInvariant()}_parent_id");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<Account> builder)
    {
        builder.Ignore(x => x.DomainEvents);
    }
}