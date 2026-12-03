using System.Globalization;
using System.Text;

namespace Janus.Infrastructure.Persistence.EF.IntegrationTests.Ingestion;

internal static class ImportPerfCsvBuilder
{
    internal static byte[] BuildExpenseImportCsv(int rowCount)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(rowCount, 0);

        var sb = new StringBuilder(rowCount * 48 + 32);
        sb.AppendLine("Date,Amount,Memo");

        for (var i = 1; i <= rowCount; i++)
        {
            sb.Append("1404/09/12,");
            sb.Append((1_000m + (i % 500)).ToString(CultureInfo.InvariantCulture));
            sb.Append(",ing-perf-");
            sb.Append(i.ToString(CultureInfo.InvariantCulture));
            sb.AppendLine();
        }

        return Encoding.UTF8.GetBytes(sb.ToString());
    }
}