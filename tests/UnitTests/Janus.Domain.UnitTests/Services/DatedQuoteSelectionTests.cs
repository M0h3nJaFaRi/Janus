using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.UnitTests.Services;

public sealed class DatedQuoteSelectionTests
{
    private sealed record Row(DateOnly On, DateTimeOffset CreatedAt, decimal Value);

    [Fact]
    public void Select_carries_forward_last_quote_before_as_of()
    {
        var rows = new[]
        {
            new Row(new DateOnly(2025, 1, 1), new DateTimeOffset(2025, 1, 1, 0, 0, 0, TimeSpan.Zero), 10m),
            new Row(new DateOnly(2025, 3, 1), new DateTimeOffset(2025, 3, 1, 0, 0, 0, TimeSpan.Zero), 12m),
        };

        var selected = DatedQuoteSelection.SelectAsOf(rows, new DateOnly(2025, 2, 15), r => r.On, r => r.CreatedAt);

        Assert.Equal(10m, selected!.Value);
    }

    [Fact]
    public void Select_uses_later_created_at_on_same_effective_on()
    {
        var on = new DateOnly(2025, 1, 1);
        var rows = new[]
        {
            new Row(on, new DateTimeOffset(2025, 1, 1, 8, 0, 0, TimeSpan.Zero), 10m),
            new Row(on, new DateTimeOffset(2025, 1, 1, 12, 0, 0, TimeSpan.Zero), 11m),
        };

        var selected = DatedQuoteSelection.SelectAsOf(rows, on, r => r.On, r => r.CreatedAt);

        Assert.Equal(11m, selected!.Value);
    }
}