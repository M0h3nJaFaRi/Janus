using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.UnitTests.Services;

public sealed class CreditPaymentReserveAllocatorTests
{
  [Fact]
  public void ComputeNextAssignedAmount_adds_purchase_to_current()
  {
    var next = CreditPaymentReserveAllocator.ComputeNextAssignedAmount(100_000m, 50_000m);
    Assert.Equal(150_000m, next);
  }
}