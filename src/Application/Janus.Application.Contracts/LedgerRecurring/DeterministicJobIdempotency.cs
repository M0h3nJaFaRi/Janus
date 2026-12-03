using System.Security.Cryptography;
using System.Text;

namespace Janus.Application.Contracts.LedgerRecurring;

/// <summary>Stable idempotency keys for scheduler-triggered commands.</summary>
public static class DeterministicJobIdempotency
{
    /// <summary>One materialization run per UTC civil day.</summary>
    public static Guid ForRecurringMaterialization(DateOnly asOfDate)
    {
        var payload = Encoding.UTF8.GetBytes($"recurring-materialize:{asOfDate:yyyy-MM-dd}");
        Span<byte> hash = stackalloc byte[32];
        SHA256.TryHashData(payload, hash, out _);
        var guidBytes = hash[..16].ToArray();
        guidBytes[6] = (byte)((guidBytes[6] & 0x0F) | 0x50);
        guidBytes[8] = (byte)((guidBytes[8] & 0x3F) | 0x80);
        return new Guid(guidBytes);
    }
}