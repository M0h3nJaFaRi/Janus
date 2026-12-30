using Janus.Domain.Models.Core.Aggregate.ExpenseShares;
using Janus.Domain.Models.Core.Aggregate.ExpenseShares.Entities;
using Janus.Domain.Models.Core.Services;
using Janus.Domain.Models.Core.Services.Planning;
using Janus.Domain.Models.Core.ValueObjects;

namespace Janus.Domain.UnitTests.Collaboration;

/// <summary>Worked numeric examples for M6 domain calculators (prompts/M6-collaboration-planning.md).</summary>
public sealed class M6FormulaWorkedExamplesTests
{
    private const string Irr = "IRR";

    [Fact]
    public void Health_score_worked_example_from_documented_weights()
    {
        // 3 mo emergency → 50; 90% budget adherence (target 100) → 90;
        // 20% DTI (worst 40%) → 50; 15% savings (target 20%) → 75.
        var result = FinancialHealthScoreCalculator.Compute(
            new FinancialHealthScoreCalculator.Input(3m, 90m, 20m, 15m));

        Assert.Equal(65m, result.TotalScore);
        Assert.Equal(50m, result.Components.Single(c => c.Code == "emergency_fund").RawScore);
        Assert.Equal(90m, result.Components.Single(c => c.Code == "budget_adherence").RawScore);
        Assert.Equal(50m, result.Components.Single(c => c.Code == "debt_to_income").RawScore);
        Assert.Equal(75m, result.Components.Single(c => c.Code == "savings_rate").RawScore);
    }

    [Fact]
    public void Loan_amortization_worked_example_nominal_12_percent_over_12_months()
    {
        var result = LoanAmortizationSimulator.Simulate(
            new LoanAmortizationSimulator.Input(10_000m, 12m, 12, 0m, 0));

        Assert.Equal(888.4879m, result.MonthlyPayment, 4);
        Assert.Equal(12.6825m, result.EffectiveAnnualRatePercent, 4);
        Assert.Equal(12, result.MonthsToPayOff);
        Assert.Equal(0m, result.Schedule.Last().Balance);
    }

    [Fact]
    public void Expense_allocation_1_2_ratio_matches_rational_split()
    {
        var total = Money.Create(900m, Irr);
        var a = Guid.CreateVersion7();
        var b = Guid.CreateVersion7();
        var weights = new[]
        {
            new ExpenseShareAllocationCalculator.ShareWeight(a, 1, 3),
            new ExpenseShareAllocationCalculator.ShareWeight(b, 2, 3),
        };

        var result = ExpenseShareAllocationCalculator.Allocate(total, weights);

        Assert.Equal(300m, result.Single(r => r.CounterpartyId == a).Owed.Amount);
        Assert.Equal(600m, result.Single(r => r.CounterpartyId == b).Owed.Amount);
    }

    [Fact]
    public void Net_balance_and_settle_up_conserves_flows()
    {
        var ledgerId = Guid.CreateVersion7();
        var payer = Guid.CreateVersion7();
        var debtor = Guid.CreateVersion7();
        var money = Money.Create(1_000m, Irr);

        var shareId = Guid.CreateVersion7();
        var share = LedgerExpenseShare.Create(
            shareId,
            ledgerId,
            "Dinner",
            money,
            payer,
            new DateOnly(2026, 1, 1),
            new[]
            {
                ExpenseShareParticipant.Create(Guid.CreateVersion7(), shareId, payer, 1, 2, Money.Create(500m, Irr)),
                ExpenseShareParticipant.Create(Guid.CreateVersion7(), shareId, debtor, 1, 2, Money.Create(500m, Irr)),
            });

        var nets = ExpenseShareNetBalanceCalculator.Compute([share], Irr);
        var transfers = MinimalTransferSettleUpCalculator.Compute(nets);

        Assert.Equal(500m, nets.Single(n => n.CounterpartyId == payer).NetAmount);
        Assert.Equal(-500m, nets.Single(n => n.CounterpartyId == debtor).NetAmount);
        Assert.Single(transfers);
        Assert.Equal(500m, transfers[0].Amount);
        Assert.Equal(debtor, transfers[0].FromCounterpartyId);
        Assert.Equal(payer, transfers[0].ToCounterpartyId);
    }

    [Fact]
    public void Budget_rebalancing_moves_surplus_to_overspend()
    {
        var food = Guid.CreateVersion7();
        var travel = Guid.CreateVersion7();
        var categories = new List<BudgetRebalancingSuggestionCalculator.CategorySnapshot>
        {
            new(food, "Food", Planned: 100m, Spent: 50m),
            new(travel, "Travel", Planned: 100m, Spent: 150m),
        };

        var suggestions = BudgetRebalancingSuggestionCalculator.Suggest(categories);

        Assert.Single(suggestions);
        Assert.Equal(food, suggestions[0].FromCategoryId);
        Assert.Equal(travel, suggestions[0].ToCategoryId);
        Assert.Equal(50m, suggestions[0].SuggestedMoveAmount);
    }
}