namespace Janus.Domain.Models.Core.Services;

/// <summary>
/// Deterministic payment-reserve envelope funding when a credit purchase is posted (LED-12).
/// </summary>
public static class CreditPaymentReserveAllocator
{
    /// <summary>
    /// Returns the new assigned funding amount after reserving the full purchase amount.
    /// </summary>
    public static decimal ComputeNextAssignedAmount(decimal currentAssigned, decimal purchaseAmount)
    {
        if (purchaseAmount < 0m)
            throw new ArgumentOutOfRangeException(nameof(purchaseAmount), "Purchase amount cannot be negative.");

        return currentAssigned + purchaseAmount;
    }
}