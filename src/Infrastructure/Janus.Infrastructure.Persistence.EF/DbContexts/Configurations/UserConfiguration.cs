using Janus.Domain.Models.Core.Aggregate.Users;
using Janus.Infrastructure.Persistence.EF.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    private const string Table = "user";

    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable(Table);

        builder.HasKey(x => x.Id).HasName(JanusDbNaming.PrimaryKey(Table));
        builder.Property(x => x.Id).AsUuidBinary();

        builder.Property(x => x.Email).HasMaxLength(JanusColumnLengths.Email);
        builder.Property(x => x.Phone).HasMaxLength(JanusColumnLengths.Phone);
        builder.Property(x => x.DisplayName).HasMaxLength(JanusColumnLengths.DisplayName).IsRequired();
        builder.Property(x => x.PreferredLocale)
               .HasMaxLength(JanusColumnLengths.PreferredLocale)
               .IsRequired()
               .HasColumnType("char(5)");

        builder.Property(x => x.CreatedAt).AsUtcDateTime();
        builder.Property(x => x.ModifiedAt).HasColumnName("updated_at").AsUtcDateTimeNullable();
        builder.Property(x => x.DeletedAt).AsUtcDateTimeNullable();

        builder.Ignore(x => x.CreatedBy);
        builder.Ignore(x => x.ModifiedBy);
        builder.Ignore(x => x.DeletedBy);
        builder.Ignore(x => x.Version);
        builder.Ignore(x => x.DomainEvents);

        builder.HasIndex(x => x.Email)
               .IsUnique()
               .HasDatabaseName(JanusDbNaming.UniqueIndex(Table, "email"))
               .HasFilter("email IS NOT NULL");

        builder.HasIndex(x => x.Phone)
               .IsUnique()
               .HasDatabaseName(JanusDbNaming.UniqueIndex(Table, "phone"))
               .HasFilter("phone IS NOT NULL");
    }
}