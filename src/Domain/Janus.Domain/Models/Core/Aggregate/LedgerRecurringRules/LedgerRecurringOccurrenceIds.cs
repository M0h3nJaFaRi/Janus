using System.Buffers.Binary;
using System.Security.Cryptography;

namespace Janus.Domain.Models.Core.Aggregate.LedgerRecurringRules;

/// <summary>Deterministic identifiers for recurring occurrences (idempotent scheduler retries).</summary>
public static class LedgerRecurringOccurrenceIds
{
    /// <summary>Returns a stable occurrence id from rule and scheduled date.</summary>
    public static Guid Create(Guid ruleId, DateOnly scheduledOn)
    {
        Span<byte> payload = stackalloc byte[24];
        ruleId.TryWriteBytes(payload);
        BinaryPrimitives.WriteInt32LittleEndian(payload[16..], scheduledOn.DayNumber);

        Span<byte> hash = stackalloc byte[32];
        SHA256.TryHashData(payload, hash, out _);

        var guidBytes = hash[..16].ToArray();
        guidBytes[6] = (byte)((guidBytes[6] & 0x0F) | 0x50);
        guidBytes[8] = (byte)((guidBytes[8] & 0x3F) | 0x80);
        return new Guid(guidBytes);
    }
}