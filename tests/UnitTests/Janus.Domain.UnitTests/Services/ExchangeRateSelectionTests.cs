using Janus.Domain.Models.Core.Aggregate.ExchangeRates;
using Janus.Domain.Models.Core.Aggregate.ExchangeRates.Enums;
using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.UnitTests.Services;

public sealed class ExchangeRateSelectionTests
{
    private static readonly DateTimeOffset T0 = new(2025, 1, 1, 0, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset T1 = new(2025, 6, 1, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Select_prefers_ledger_override_over_global()
    {
        var ledgerId = Guid.NewGuid();
        var global = ExchangeRate.Create(Guid.NewGuid(), "USD", "IRR", 40_000m, T0, occurredAtUtc: T0);
        var ledger = ExchangeRate.Create(
            Guid.NewGuid(),
            "USD",
            "IRR",
            42_000m,
            T0,
            ledgerId: ledgerId,
            occurredAtUtc: T0);

        var selected = ExchangeRateSelection.SelectForPosting(
            [global, ledger],
            "USD",
            "IRR",
            T1,
            ledgerId);

        Assert.NotNull(selected);
        Assert.Equal(42_000m, selected!.Rate);
        Assert.True(selected.LedgerScoped);
    }

    [Fact]
    public void Select_uses_latest_effective_rate_not_in_future()
    {
        var older = ExchangeRate.Create(Guid.NewGuid(), "USD", "IRR", 40_000m, T0, occurredAtUtc: T0);
        var newer = ExchangeRate.Create(
            Guid.NewGuid(),
            "USD",
            "IRR",
            41_000m,
            T0.AddMonths(3),
            occurredAtUtc: T0);

        var selected = ExchangeRateSelection.SelectForPosting(
            [older, newer],
            "USD",
            "IRR",
            T1);

        Assert.Equal(41_000m, selected!.Rate);
    }

    [Fact]
    public void Select_supports_inverse_pair_orientation()
    {
        var inverse = ExchangeRate.Create(Guid.NewGuid(), "IRR", "USD", 42_000m, T0, occurredAtUtc: T0);

        var selected = ExchangeRateSelection.SelectForPosting([inverse], "USD", "IRR", T1);

        Assert.NotNull(selected);
        Assert.Equal("IRR", selected!.BaseCurrencyCode);
        Assert.Equal("USD", selected.QuoteCurrencyCode);
    }
}