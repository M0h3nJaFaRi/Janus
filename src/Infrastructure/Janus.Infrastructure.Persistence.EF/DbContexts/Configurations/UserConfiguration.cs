using Janus.Domain.Models.Core.Aggregate.Users;
using Janus.Infrastructure.Persistence.EF.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;

internal sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("user");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id);

        builder.Property(x => x.Email).HasMaxLength(320);
        builder.Property(x => x.Phone).HasMaxLength(20);
        builder.Property(x => x.DisplayName).HasMaxLength(200).IsRequired();
        builder.Property(x => x.PreferredLocale).HasMaxLength(5).IsRequired().HasColumnType("char(5)");

        builder.Property(x => x.CreatedAt).AsUtcDateTime();
        builder.Property(x => x.ModifiedAt).HasColumnName("updated_at").AsUtcDateTimeNullable();
        builder.Property(x => x.DeletedAt).AsUtcDateTimeNullable();

        builder.Ignore(x => x.CreatedBy);
        builder.Ignore(x => x.ModifiedBy);
        builder.Ignore(x => x.DeletedBy);
        builder.Ignore(x => x.Version);
        builder.Ignore(x => x.DomainEvents);

        builder.HasIndex(x => x.Email).IsUnique().HasFilter("email IS NOT NULL");
        builder.HasIndex(x => x.Phone).IsUnique().HasFilter("phone IS NOT NULL");
    }
}