using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.UnitTests.Services;

public sealed class JalaliCalendarConversionTests
{
    [Fact]
    public void ToJalali_known_gregorian_date()
    {
        var gregorian = new DateOnly(2025, 3, 21);
        var jalali = JalaliCalendarConversion.ToJalali(gregorian);

        Assert.Equal(1404, jalali.Year);
        Assert.Equal(1, jalali.Month);
        Assert.Equal(1, jalali.Day);
    }

    [Fact]
    public void Round_trip_gregorian_jalali()
    {
        var original = new DateOnly(2024, 7, 15);
        var jalali = JalaliCalendarConversion.ToJalali(original);
        var roundTrip = JalaliCalendarConversion.ToGregorian(jalali.Year, jalali.Month, jalali.Day);

        Assert.Equal(original, roundTrip);
    }
}