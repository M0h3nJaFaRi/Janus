using Common.Domain.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Configurations;
internal abstract class JanusConfiguration<TEntity, TKey> : IEntityTypeConfiguration<TEntity>
where TEntity : Entity<TKey>
where TKey : notnull
{
    public void Configure(EntityTypeBuilder<TEntity> builder)
    {
        var columnOrder = new ColumnOrder();

        builder.ToTable(GetTableName());

        ConfigureIgnoredProperties(builder);

        ConfigurePrimaryKey(builder, columnOrder);

        ConfigureNormalColumns(builder, columnOrder);

        ConfigureForeignKeys(builder, columnOrder);

        ConfigureRelationships(builder);

        ConfigureAudit(builder, columnOrder);

        ConfigureIndexes(builder);
    }

    protected virtual string GetTableName() => typeof(TEntity).Name.ToLowerInvariant();
    protected abstract void ConfigurePrimaryKey(EntityTypeBuilder<TEntity> builder, ColumnOrder order);
    protected abstract void ConfigureNormalColumns(EntityTypeBuilder<TEntity> builder, ColumnOrder order);
    protected abstract void ConfigureForeignKeys(EntityTypeBuilder<TEntity> builder, ColumnOrder order);
    protected abstract void ConfigureRelationships(EntityTypeBuilder<TEntity> builder);
    protected abstract void ConfigureIndexes(EntityTypeBuilder<TEntity> builder);
    protected abstract void ConfigureIgnoredProperties(EntityTypeBuilder<TEntity> builder);
    protected virtual void ConfigureAudit(EntityTypeBuilder<TEntity> builder, ColumnOrder order)
    {
        builder.Property(x => x.CreatedAt)
               .HasColumnName("created_at")
               .HasColumnType("datetime(6)")
               .HasColumnOrder(order.Next())
               .HasComment("Record creation date and time in UTC.")
               .IsRequired();

        builder.Property(x => x.CreatedBy)
               .HasColumnName("created_by")
               .HasColumnType("bigint unsigned")
               .HasColumnOrder(order.Next())
               .HasComment("Identifier of the user who created the record.")
               .IsRequired(false);

        builder.Property(x => x.ModifiedAt)
               .HasColumnName("updated_at")
               .HasColumnType("datetime(6)")
               .HasColumnOrder(order.Next())
               .HasComment("Last record modification date and time in UTC.")
               .IsRequired(false);

        builder.Property(x => x.ModifiedBy)
               .HasColumnName("modified_by")
               .HasColumnType("bigint unsigned")
               .HasColumnOrder(order.Next())
               .HasComment("Identifier of the user who last modified the record.")
               .IsRequired(false);

        builder.Property(x => x.DeletedAt)
               .HasColumnName("deleted_at")
               .HasColumnType("datetime(6)")
               .HasColumnOrder(order.Next())
               .HasComment("Record soft deletion date and time in UTC.")
               .IsRequired(false);

        builder.Property(x => x.DeletedBy)
               .HasColumnName("deleted_by")
               .HasColumnType("bigint unsigned")
               .HasColumnOrder(order.Next())
               .HasComment("Identifier of the user who deleted the record.")
               .IsRequired(false);

        builder.Property(x => x.Version)
               .HasColumnName("row_version")
               .HasColumnType("bigint unsigned")
               .HasColumnOrder(order.Next())
               .HasComment("Record version used for optimistic concurrency control.")
               .IsRequired()
               .IsConcurrencyToken();
    }
    protected sealed class ColumnOrder
    {
        private int _order;
        public int Next() => ++_order;
    }
}