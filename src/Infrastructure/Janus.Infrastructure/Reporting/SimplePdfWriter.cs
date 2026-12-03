using System.Globalization;
using System.Text;

namespace Janus.Infrastructure.Reporting;

/// <summary>Minimal single-page PDF writer for tabular text (RPT-08).</summary>
internal static class SimplePdfWriter
{
    public static byte[] WriteTextDocument(string title, string body)
    {
        var lines = body.Replace('\r', '\n').Split('\n', StringSplitOptions.RemoveEmptyEntries);
        var streamContent = new StringBuilder();
        streamContent.AppendLine("BT");
        streamContent.AppendLine("/F1 10 Tf");
        streamContent.AppendLine("50 750 Td");
        streamContent.AppendLine($"({Escape(title)}) Tj");

        foreach (var line in lines.Take(60))
        {
            streamContent.AppendLine("0 -14 Td");
            streamContent.AppendLine($"({Escape(line)}) Tj");
        }

        streamContent.AppendLine("ET");

        var streamBytes = Encoding.ASCII.GetBytes(streamContent.ToString());
        var xrefStart = 380 + streamBytes.Length;
        var obj5Offset = (320 + streamBytes.Length).ToString("D3", CultureInfo.InvariantCulture);

        var pdf = new StringBuilder();
        pdf.AppendLine("%PDF-1.4");
        pdf.AppendLine("1 0 obj<< /Type /Catalog /Pages 2 0 R >>endobj");
        pdf.AppendLine("2 0 obj<< /Type /Pages /Kids [3 0 R] /Count 1 >>endobj");
        pdf.AppendLine("3 0 obj<< /Type /Page /Parent 2 0 R /MediaBox [0 0 612 792] /Contents 4 0 R /Resources << /Font << /F1 5 0 R >> >> >>endobj");
        pdf.Append("4 0 obj<< /Length ");
        pdf.Append(streamBytes.Length);
        pdf.AppendLine(" >>stream");
        pdf.Append(Encoding.ASCII.GetString(streamBytes));
        pdf.AppendLine("endstream");
        pdf.AppendLine("endobj");
        pdf.AppendLine("5 0 obj<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>endobj");
        pdf.AppendLine("xref");
        pdf.AppendLine("0 6");
        pdf.AppendLine("0000000000 65535 f ");
        pdf.AppendLine("0000000009 00000 n ");
        pdf.AppendLine("0000000058 00000 n ");
        pdf.AppendLine("0000000115 00000 n ");
        pdf.AppendLine("0000000244 00000 n ");
        pdf.AppendLine("0000000" + obj5Offset + " 00000 n ");
        pdf.AppendLine("trailer<< /Size 6 /Root 1 0 R >>");
        pdf.AppendLine("startxref");
        pdf.AppendLine(xrefStart.ToString(CultureInfo.InvariantCulture));
        pdf.AppendLine("%%EOF");

        return Encoding.ASCII.GetBytes(pdf.ToString());
    }

    private static string Escape(string text) =>
        text.Replace('\\', '/').Replace('(', '[').Replace(')', ']');
}