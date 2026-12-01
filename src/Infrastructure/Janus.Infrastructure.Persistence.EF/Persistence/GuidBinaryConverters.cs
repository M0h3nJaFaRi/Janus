using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Janus.Infrastructure.Persistence.EF.Persistence;

/// <summary>
/// UUIDv7 / Guid as MySQL <c>BINARY(16)</c> (ADR 0002).
/// </summary>
internal static class GuidBinaryConverters
{
    public static readonly ValueConverter<Guid, byte[]> GuidToBytes = new(
        g => g.ToByteArray(),
        b => new Guid(b),
        mappingHints: new ConverterMappingHints(size: 16));

    public static readonly ValueConverter<Guid?, byte[]> NullableGuidToBytes = new(
        g => g.HasValue ? g.Value.ToByteArray() : null!,
        b => b == null ? null : new Guid(b),
        mappingHints: new ConverterMappingHints(size: 16));
}