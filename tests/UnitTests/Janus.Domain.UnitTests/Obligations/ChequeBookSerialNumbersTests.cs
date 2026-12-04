using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.UnitTests.Obligations;

public sealed class ChequeBookSerialNumbersTests
{
    [Fact]
    public void Numeric_start_increments_with_fixed_width()
    {
        var serials = ChequeBookSerialNumbers.BuildRange("001234", 3);
        Assert.Equal(["001234", "001235", "001236"], serials);
    }

    [Fact]
    public void Non_numeric_start_appends_sequence_suffix()
    {
        var serials = ChequeBookSerialNumbers.BuildRange("ABC", 2);
        Assert.Equal(["ABC-1", "ABC-2"], serials);
    }
}