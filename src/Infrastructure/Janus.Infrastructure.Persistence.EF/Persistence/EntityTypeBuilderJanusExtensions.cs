using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Janus.Infrastructure.Persistence.EF.Persistence;

internal static class EntityTypeBuilderJanusExtensions
{
    public static PropertyBuilder<Guid> AsUuidBinary(this PropertyBuilder<Guid> property) =>
        property.HasColumnType("binary(16)")
                .HasConversion(GuidBinaryConverters.GuidToBytes);

    public static PropertyBuilder<Guid?> AsNullableUuidBinary(this PropertyBuilder<Guid?> property) =>
        property.HasColumnType("binary(16)")
                .HasConversion(GuidBinaryConverters.NullableGuidToBytes);

    public static PropertyBuilder<TEnum> AsUnsignedEnumColumn<TEnum>(this PropertyBuilder<TEnum> property)
        where TEnum : struct, Enum =>
        property.HasColumnType("tinyint unsigned");

    public static PropertyBuilder<DateTimeOffset> AsUtcDateTime(this PropertyBuilder<DateTimeOffset> property) =>
        property.HasColumnType("datetime(6)");

    public static PropertyBuilder<DateTimeOffset?> AsUtcDateTimeNullable(this PropertyBuilder<DateTimeOffset?> property) =>
        property.HasColumnType("datetime(6)");

    public static PropertyBuilder<uint> AsRowVersion(this PropertyBuilder<uint> property) =>
        property.HasColumnName("row_version")
                .HasColumnType("bigint unsigned")
                .IsConcurrencyToken();
}