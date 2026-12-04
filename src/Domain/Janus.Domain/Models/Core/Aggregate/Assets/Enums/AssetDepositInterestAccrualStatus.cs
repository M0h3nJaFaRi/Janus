namespace Janus.Domain.Models.Core.Aggregate.Assets.Enums;

/// <summary>Posting state for a deposit interest accrual slice.</summary>
public enum AssetDepositInterestAccrualStatus : byte
{
    Pending = 0,
    Posted = 1,
    Skipped = 2,
}