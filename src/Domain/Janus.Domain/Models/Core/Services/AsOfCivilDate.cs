namespace Janus.Domain.Models.Core.Services;

/// <summary>Maps civil <c>as_of</c> dates to UTC instants for rate lookup (end of civil day, UTC).</summary>
public static class AsOfCivilDate
{
    /// <summary>Last representable instant on <paramref name="asOf"/> in UTC (inclusive for FX selection).</summary>
    public static DateTimeOffset EndOfDayUtc(DateOnly asOf)
    {
        var start = asOf.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        return new DateTimeOffset(start.AddDays(1).AddTicks(-1), TimeSpan.Zero);
    }
}