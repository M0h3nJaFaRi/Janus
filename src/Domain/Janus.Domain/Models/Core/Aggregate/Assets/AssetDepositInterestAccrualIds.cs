using System.Buffers.Binary;
using System.Security.Cryptography;

namespace Janus.Domain.Models.Core.Aggregate.Assets;

/// <summary>Deterministic accrual identifiers (scheduler idempotency).</summary>
public static class AssetDepositInterestAccrualIds
{
    /// <summary>Returns a stable accrual id from asset and period end.</summary>
    public static Guid Create(Guid assetId, DateOnly periodEndOn)
    {
        Span<byte> payload = stackalloc byte[24];
        assetId.TryWriteBytes(payload);
        BinaryPrimitives.WriteInt32LittleEndian(payload[16..], periodEndOn.DayNumber);

        Span<byte> hash = stackalloc byte[32];
        SHA256.TryHashData(payload, hash, out _);

        var guidBytes = hash[..16].ToArray();
        guidBytes[6] = (byte)((guidBytes[6] & 0x0F) | 0x50);
        guidBytes[8] = (byte)((guidBytes[8] & 0x3F) | 0x80);
        return new Guid(guidBytes);
    }
}