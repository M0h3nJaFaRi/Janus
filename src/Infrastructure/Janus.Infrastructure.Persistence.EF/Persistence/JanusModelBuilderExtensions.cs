using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Janus.Infrastructure.Persistence.EF.Persistence;

/// <summary>
/// Applies Janus relational naming after entity configurations are registered.
/// </summary>
internal static class JanusModelBuilderExtensions
{
    public static void ApplyJanusRelationalNaming(this ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            var tableName = entityType.GetTableName();
            if (string.IsNullOrEmpty(tableName))
                continue;

            ApplySnakeCaseColumnNames(entityType, tableName);
            ApplyPrimaryKeyName(entityType, tableName);
            ApplyIndexNames(entityType, tableName);
            ApplyForeignKeyNames(entityType, tableName);
        }
    }

    private static void ApplySnakeCaseColumnNames(IMutableEntityType entityType, string tableName)
    {
        var tableIdentifier = StoreObjectIdentifier.Table(tableName, entityType.GetSchema());

        foreach (var property in entityType.GetProperties())
        {
            var columnName = property.GetColumnName(tableIdentifier);
            if (string.IsNullOrEmpty(columnName))
                continue;

            if (string.Equals(columnName, property.Name, StringComparison.Ordinal))
                property.SetColumnName(JanusDbNaming.ToSnakeCase(property.Name));
        }
    }

    private static void ApplyPrimaryKeyName(IMutableEntityType entityType, string tableName)
    {
        var primaryKey = entityType.FindPrimaryKey();
        if (primaryKey is null)
            return;

        var name = primaryKey.GetName();
        if (string.IsNullOrEmpty(name) || name.StartsWith("PK_", StringComparison.Ordinal))
            primaryKey.SetName(JanusDbNaming.PrimaryKey(tableName));
    }

    private static void ApplyIndexNames(IMutableEntityType entityType, string tableName)
    {
        foreach (var index in entityType.GetIndexes())
        {
            var existing = index.GetDatabaseName();
            if (!string.IsNullOrEmpty(existing) && !existing.StartsWith("IX_", StringComparison.Ordinal))
                continue;

            var columns = index.Properties
                .Select(p => JanusDbNaming.ToSnakeCase(p.Name))
                .ToArray();

            var databaseName = index.IsUnique
                ? JanusDbNaming.UniqueIndex(tableName, columns)
                : JanusDbNaming.Index(tableName, columns);

            index.SetDatabaseName(databaseName);
        }
    }

    private static void ApplyForeignKeyNames(IMutableEntityType entityType, string tableName)
    {
        foreach (var foreignKey in entityType.GetForeignKeys())
        {
            var existing = foreignKey.GetConstraintName();
            if (!string.IsNullOrEmpty(existing) && !existing.StartsWith("FK_", StringComparison.Ordinal))
                continue;

            var column = foreignKey.Properties.FirstOrDefault();
            if (column is null)
                continue;

            var columnSnake = JanusDbNaming.ToSnakeCase(column.Name);
            foreignKey.SetConstraintName(JanusDbNaming.ForeignKey(tableName, columnSnake));
        }
    }
}