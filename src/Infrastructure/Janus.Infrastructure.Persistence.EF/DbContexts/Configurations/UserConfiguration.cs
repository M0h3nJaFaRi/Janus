using Janus.Domain.Models.Core.Aggregate.Users;
using Janus.Domain.Models.Core.Aggregate.Users.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class UserConfiguration : JanusConfiguration<User, Guid>
{
    protected override string GetTableName() => nameof(User).ToLowerInvariant();

    protected override void ConfigurePrimaryKey(EntityTypeBuilder<User> builder, ColumnOrder order)
    {
        builder.HasKey(x => x.Id)
               .HasName($"pk_{nameof(User).ToLowerInvariant()}");

        builder.Property(x => x.Id)
               .HasColumnName(nameof(User.Id).ToLowerInvariant())
               .HasColumnOrder(order.Next())
               .HasComment("Primary key.")
               .HasColumnType("binary(16)")
               .HasConversion(g => g.ToByteArray(), b => new Guid(b));
    }

    protected override void ConfigureNormalColumns(EntityTypeBuilder<User> builder, ColumnOrder order)
    {
        builder.Property(x => x.Email)
               .HasColumnName(nameof(User.Email).ToLowerInvariant())
               .HasColumnOrder(order.Next())
               .HasMaxLength(320)
               .IsRequired(false)
               .HasColumnType("varchar(320)")
               .HasComment("Unique email when the user signs in with email.");

        builder.Property(x => x.Phone)
               .HasColumnName(nameof(User.Phone).ToLowerInvariant())
               .HasColumnOrder(order.Next())
               .HasMaxLength(20)
               .IsRequired(false)
               .HasColumnType("varchar(20)")
               .HasComment("E.164 normalized phone.");

        builder.Property(x => x.DisplayName)
               .HasColumnName("display_name")
               .HasColumnOrder(order.Next())
               .HasMaxLength(500)
               .IsRequired()
               .HasColumnType("varchar(500)")
               .HasComment("Name shown in the product UI.");

        builder.Property(x => x.PreferredLocale)
               .HasColumnName("preferred_locale")
               .HasColumnOrder(order.Next())
               .HasMaxLength(5)
               .IsRequired()
               .HasColumnType("char(5)")
               .HasComment("BCP 47 locale (e.g. fa-IR).");

        builder.Property(x => x.AppLockMode)
               .HasColumnName("app_lock_mode")
               .HasColumnOrder(order.Next())
               .HasColumnType("tinyint unsigned")
               .HasDefaultValue(AppLockMode.None)
               .HasComment("CLT-01 app lock mode preference (no secrets).");

        builder.Property(x => x.HideAmountsEnabled)
               .HasColumnName("hide_amounts_enabled")
               .HasColumnOrder(order.Next())
               .HasColumnType("bit(1)")
               .HasDefaultValue(false)
               .HasComment("CLT-02 hide amounts in client UI.");
    }

    protected override void ConfigureForeignKeys(EntityTypeBuilder<User> builder, ColumnOrder order)
    {
    }

    protected override void ConfigureRelationships(EntityTypeBuilder<User> builder)
    {
    }

    protected override void ConfigureIndexes(EntityTypeBuilder<User> builder)
    {
        builder.HasIndex(x => x.Email)
               .IsUnique()
               .HasDatabaseName($"ux_{nameof(User).ToLowerInvariant()}_email")
               .HasFilter("email IS NOT NULL");

        builder.HasIndex(x => x.Phone)
               .IsUnique()
               .HasDatabaseName($"ux_{nameof(User).ToLowerInvariant()}_phone")
               .HasFilter("phone IS NOT NULL");
    }

    protected override void ConfigureIgnoredProperties(EntityTypeBuilder<User> builder)
    {
        builder.Ignore(x => x.CreatedBy);
        builder.Ignore(x => x.ModifiedBy);
        builder.Ignore(x => x.DeletedBy);
        builder.Ignore(x => x.Version);
        builder.Ignore(x => x.DomainEvents);
    }

    protected override void ConfigureAudit(EntityTypeBuilder<User> builder, ColumnOrder order)
    {
        builder.Property(x => x.CreatedAt)
               .HasColumnName("created_at")
               .HasColumnType("datetime(6)")
               .HasColumnOrder(order.Next())
               .HasComment("Record creation date and time in UTC.")
               .IsRequired();

        builder.Property(x => x.ModifiedAt)
               .HasColumnName("updated_at")
               .HasColumnType("datetime(6)")
               .HasColumnOrder(order.Next())
               .HasComment("Last record modification date and time in UTC.")
               .IsRequired(false);

        builder.Property(x => x.DeletedAt)
               .HasColumnName("deleted_at")
               .HasColumnType("datetime(6)")
               .HasColumnOrder(order.Next())
               .HasComment("Record soft deletion date and time in UTC.")
               .IsRequired(false);
    }
}