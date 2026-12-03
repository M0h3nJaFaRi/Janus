using System.Globalization;
using System.Text;

namespace Janus.Domain.Models.Core.Services;

/// <summary>
/// Normalizes Persian digits and import numeric/date text (ING-01).
/// </summary>
public static class ImportTextNormalization
{
    private const string PersianDigits = "۰۱۲۳۴۵۶۷۸۹";
    private const string ArabicDigits = "٠١٢٣٤٥٦٧٨٩";

    /// <summary>Maps Persian/Arabic digits to ASCII 0-9.</summary>
    public static string NormalizeDigits(string input)
    {
        ArgumentNullException.ThrowIfNull(input);
        if (input.Length == 0)
            return input;

        var sb = new StringBuilder(input.Length);
        foreach (var ch in input)
        {
            var p = PersianDigits.IndexOf(ch);
            if (p >= 0) { sb.Append((char)('0' + p)); continue; }

            var a = ArabicDigits.IndexOf(ch);
            if (a >= 0) { sb.Append((char)('0' + a)); continue; }

            sb.Append(ch);
        }

        return sb.ToString();
    }

    /// <summary>
    /// Parses amount text after digit normalization (strips grouping separators).
    /// </summary>
    public static bool TryParseAmount(string? raw, bool amountIsToman, out decimal amount)
    {
        amount = 0m;
        if (string.IsNullOrWhiteSpace(raw))
            return false;

        var normalized = NormalizeDigits(raw.Trim())
            .Replace("٬", string.Empty, StringComparison.Ordinal)
            .Replace(",", string.Empty, StringComparison.Ordinal)
            .Replace(" ", string.Empty, StringComparison.Ordinal);

        if (!decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out amount))
            return false;

        if (amountIsToman)
            amount *= 10m;

        return amount > 0m;
    }
}