using System.Text;

namespace Janus.Infrastructure.Persistence.EF.Persistence;

/// <summary>
/// MySQL identifier helpers for Janus EF models.
/// </summary>
internal static class JanusDbNaming
{
    public static string ToSnakeCase(string name)
    {
        if (string.IsNullOrEmpty(name))
            return name;

        var buffer = new StringBuilder(name.Length + 8);
        for (var i = 0; i < name.Length; i++)
        {
            var c = name[i];
            if (char.IsUpper(c))
            {
                if (i > 0)
                    buffer.Append('_');

                buffer.Append(char.ToLowerInvariant(c));
            }
            else
            {
                buffer.Append(c);
            }
        }

        return buffer.ToString();
    }

    public static string PrimaryKey(string tableName) => $"pk_{tableName}";

    public static string ForeignKey(string tableName, string columnSnakeCase) => $"fk_{tableName}_{columnSnakeCase}";

    public static string UniqueIndex(string tableName, params string[] columnSnakeCases) =>
        $"ux_{tableName}_{string.Join('_', columnSnakeCases)}";

    public static string Index(string tableName, params string[] columnSnakeCases) =>
        $"ix_{tableName}_{string.Join('_', columnSnakeCases)}";
}