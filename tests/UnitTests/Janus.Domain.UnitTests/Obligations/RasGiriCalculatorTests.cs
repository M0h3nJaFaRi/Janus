using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.UnitTests.Obligations;

public sealed class RasGiriCalculatorTests
{
  private static readonly Guid Id1 = Guid.Parse("018f0000-0000-7000-8000-000000000101");
  private static readonly Guid Id2 = Guid.Parse("018f0000-0000-7000-8000-000000000102");

  [Fact]
  public void Compute_single_cheque_matches_day_offset()
  {
    var reference = new DateOnly(2026, 1, 1);
    var result = RasGiriCalculator.Compute(
      [new RasGiriCalculator.RasGiriItem(Id1, new DateOnly(2026, 1, 11), 100m)],
      reference);

    Assert.Equal(100m, result.TotalAmount);
    Assert.Equal(10m, result.WeightedDayOffset);
    Assert.Equal(new DateOnly(2026, 1, 11), result.WeightedAverageDueOn);
  }

  [Fact]
  public void Compute_weighted_average_matches_reference_vectors()
  {
    var reference = new DateOnly(2026, 1, 1);
    var result = RasGiriCalculator.Compute(
      [
        new RasGiriCalculator.RasGiriItem(Id1, new DateOnly(2026, 1, 11), 100m),
        new RasGiriCalculator.RasGiriItem(Id2, new DateOnly(2026, 2, 10), 200m),
      ],
      reference);

    Assert.Equal(300m, result.TotalAmount);
    Assert.Equal(30m, result.WeightedDayOffset);
    Assert.Equal(new DateOnly(2026, 1, 31), result.WeightedAverageDueOn);
  }

  [Fact]
  public void Compute_rejects_empty_items()
  {
    Assert.Throws<ArgumentException>(() => RasGiriCalculator.Compute([], new DateOnly(2026, 1, 1)));
  }
}