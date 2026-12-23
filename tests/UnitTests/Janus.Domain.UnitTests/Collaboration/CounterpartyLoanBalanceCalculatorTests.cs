using Janus.Domain.Models.Core.Aggregate.Counterparties.Enums;
using Janus.Domain.Models.Core.Services;
using Janus.Domain.Models.Core.ValueObjects;
using Xunit;

namespace Janus.Domain.UnitTests.Collaboration;

public sealed class CounterpartyLoanBalanceCalculatorTests
{
    private const string Irr = "IRR";

    [Fact]
    public void Compute_empty_entries_yield_zero_balances()
    {
        var result = CounterpartyLoanBalanceCalculator.Compute([], Irr);

        Assert.Equal(0m, result.Receivable.Amount);
        Assert.Equal(0m, result.Payable.Amount);
        Assert.Equal(Irr, result.Receivable.Currency.Value);
    }

    [Fact]
    public void Compute_open_and_partial_settle_receivable()
    {
        var lines = new List<CounterpartyLoanBalanceCalculator.EntryLine>
        {
            new(CounterpartyLoanEntryKind.OpenReceivable, Money.Create(1_000_000m, Irr)),
            new(CounterpartyLoanEntryKind.SettleReceivable, Money.Create(400_000m, Irr)),
        };

        var result = CounterpartyLoanBalanceCalculator.Compute(lines, Irr);

        Assert.Equal(600_000m, result.Receivable.Amount);
        Assert.Equal(0m, result.Payable.Amount);
    }

    [Fact]
    public void Compute_open_and_settle_payable_independently()
    {
        var lines = new List<CounterpartyLoanBalanceCalculator.EntryLine>
        {
            new(CounterpartyLoanEntryKind.OpenPayable, Money.Create(500_000m, Irr)),
            new(CounterpartyLoanEntryKind.SettlePayable, Money.Create(200_000m, Irr)),
            new(CounterpartyLoanEntryKind.OpenReceivable, Money.Create(100_000m, Irr)),
        };

        var result = CounterpartyLoanBalanceCalculator.Compute(lines, Irr);

        Assert.Equal(100_000m, result.Receivable.Amount);
        Assert.Equal(300_000m, result.Payable.Amount);
    }

    [Fact]
    public void Compute_ignores_other_currencies()
    {
        var lines = new List<CounterpartyLoanBalanceCalculator.EntryLine>
        {
            new(CounterpartyLoanEntryKind.OpenReceivable, Money.Create(50m, "USD")),
            new(CounterpartyLoanEntryKind.OpenReceivable, Money.Create(10m, Irr)),
        };

        var result = CounterpartyLoanBalanceCalculator.Compute(lines, Irr);

        Assert.Equal(10m, result.Receivable.Amount);
        Assert.Equal(0m, result.Payable.Amount);
    }

    [Fact]
    public void Compute_over_settlement_yields_negative_receivable()
    {
        var lines = new List<CounterpartyLoanBalanceCalculator.EntryLine>
        {
            new(CounterpartyLoanEntryKind.OpenReceivable, Money.Create(100m, Irr)),
            new(CounterpartyLoanEntryKind.SettleReceivable, Money.Create(150m, Irr)),
        };

        var result = CounterpartyLoanBalanceCalculator.Compute(lines, Irr);

        Assert.Equal(-50m, result.Receivable.Amount);
    }
}