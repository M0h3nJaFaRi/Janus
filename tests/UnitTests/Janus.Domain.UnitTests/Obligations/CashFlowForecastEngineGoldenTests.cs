using Janus.Domain.Models.Core.Aggregate.Obligations.Enums;
using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.UnitTests.Obligations;

public sealed class CashFlowForecastEngineGoldenTests
{
  private static readonly Guid InstallmentId = Guid.Parse("018f0000-0000-7000-8000-000000000201");
  private static readonly Guid ChequeId = Guid.Parse("018f0000-0000-7000-8000-000000000202");
  private static readonly Guid IncomeId = Guid.Parse("018f0000-0000-7000-8000-000000000203");

  [Fact]
  public void Golden_mixed_payable_and_receivable_with_shortfall_window()
  {
    var asOf = new DateOnly(2026, 1, 1);
    var movements = new[]
    {
      new CashFlowForecastMovement(InstallmentId, CashFlowSourceKind.ObligationInstallment, ObligationDirection.Payable, CashFlowCertainty.Certain, new DateOnly(2026, 1, 5), -80m, "loan"),
      new CashFlowForecastMovement(ChequeId, CashFlowSourceKind.ObligationSingleDue, ObligationDirection.Receivable, CashFlowCertainty.Certain, new DateOnly(2026, 1, 10), 50m, "cheque"),
      new CashFlowForecastMovement(IncomeId, CashFlowSourceKind.RecurringOccurrence, null, CashFlowCertainty.Probable, new DateOnly(2026, 1, 15), 100m, "salary"),
    };

    var result = CashFlowForecastEngine.Build(asOf, horizonDays: 30, "IRR", openingLiquidBalance: 10m, movements);

    Assert.Equal(-70m, result.LowestBalance);
    Assert.Equal(new DateOnly(2026, 1, 5), result.LowestBalanceOn);
    Assert.Single(result.ShortfallWindows);
    Assert.Equal(new DateOnly(2026, 1, 5), result.ShortfallWindows[0].StartOn);
    Assert.Equal(new DateOnly(2026, 1, 14), result.ShortfallWindows[0].EndOn);
    Assert.Equal(80m, result.Buckets.First(b => b.PeriodStart == new DateOnly(2026, 1, 15)).ClosingBalance);
  }

  [Fact]
  public void Golden_weekly_bucket_appears_after_daily_window()
  {
    var asOf = new DateOnly(2026, 1, 1);
    var movement = new CashFlowForecastMovement(
      InstallmentId,
      CashFlowSourceKind.ObligationInstallment,
      ObligationDirection.Payable,
      CashFlowCertainty.Certain,
      new DateOnly(2026, 4, 15),
      -25m,
      "future");

    var result = CashFlowForecastEngine.Build(asOf, CashFlowForecastEngine.DefaultHorizonDays, "IRR", 100m, [movement]);

    Assert.Contains(result.Buckets, b => b.IsWeeklyAggregate && b.PeriodStart > asOf.AddDays(CashFlowForecastEngine.DailyBucketDays));
    Assert.Equal(75m, result.Buckets.Last().ClosingBalance);
  }

  [Fact]
  public void Golden_multi_currency_uses_functional_converter_delegate()
  {
    var asOf = new DateOnly(2026, 1, 1);
    decimal ToUsd(decimal amount, string code) => code == "USD" ? amount : amount / 42_000m;

    var obligationMovements = new[]
    {
      new CashFlowForecastMovement(
        ChequeId,
        CashFlowSourceKind.ObligationSingleDue,
        ObligationDirection.Payable,
        CashFlowCertainty.Certain,
        new DateOnly(2026, 1, 20),
        -ToUsd(42_000m, "IRR"),
        "usd cheque"),
    };

    var result = CashFlowForecastEngine.Build(asOf, 60, "USD", 5m, obligationMovements);
    Assert.Equal(-1m, result.Movements.Single().FunctionalImpact);
    Assert.Equal(4m, result.Buckets.First(b => b.PeriodStart == new DateOnly(2026, 1, 20)).ClosingBalance);
  }
}