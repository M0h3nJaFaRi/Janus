namespace Janus.Domain.Models.Core.Services;

/// <summary>Builds per-leaf printed serial numbers from a book start serial (OBL-06).</summary>
public static class ChequeBookSerialNumbers
{
    /// <summary>
    /// When <paramref name="serialStart"/> is all digits, increments with fixed width padding;
    /// otherwise appends <c>-{sequence}</c> to the prefix.
    /// </summary>
    public static IReadOnlyList<string> BuildRange(string serialStart, int leafCount)
    {
        if (leafCount < 1)
            throw new ArgumentOutOfRangeException(nameof(leafCount));

        var trimmed = serialStart.Trim();
        if (trimmed.Length == 0)
            throw new ArgumentException("Serial start is required.", nameof(serialStart));

        if (ulong.TryParse(trimmed, out var numericStart))
        {
            var width = trimmed.Length;
            var list = new string[leafCount];
            for (var i = 0; i < leafCount; i++)
            {
                var value = numericStart + (ulong)i;
                list[i] = value.ToString().PadLeft(width, '0');
            }

            return list;
        }

        return Enumerable.Range(1, leafCount).Select(i => $"{trimmed}-{i}").ToArray();
    }
}