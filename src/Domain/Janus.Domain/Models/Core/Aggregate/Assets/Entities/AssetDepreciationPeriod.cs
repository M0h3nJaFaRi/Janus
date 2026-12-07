using Common.Domain.Core;
using Janus.Domain.Models.Core.Abstractions;

namespace Janus.Domain.Models.Core.Aggregate.Assets.Entities;

/// <summary>One deterministic period row in a depreciation schedule.</summary>
public sealed class AssetDepreciationPeriod : Entity<Guid>, ILedgerScoped
{
    private AssetDepreciationPeriod() { }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>Parent schedule identifier.</summary>
    public Guid ScheduleId { get; private set; }

    /// <summary>1-based period index.</summary>
    public int PeriodIndex { get; private set; }

    /// <summary>Inclusive period end (civil date).</summary>
    public DateOnly PeriodEndOn { get; private set; }

    /// <summary>Book value at period start.</summary>
    public decimal OpeningBookValue { get; private set; }

    /// <summary>Depreciation charged in the period.</summary>
    public decimal DepreciationAmount { get; private set; }

    /// <summary>Book value after the period charge.</summary>
    public decimal ClosingBookValue { get; private set; }

    internal static AssetDepreciationPeriod Create(
        Guid id,
        Guid ledgerId,
        Guid scheduleId,
        int periodIndex,
        DateOnly periodEndOn,
        decimal openingBookValue,
        decimal depreciationAmount,
        decimal closingBookValue,
        ulong? createdBy = null) =>
        new(id, createdBy)
        {
            LedgerId = ledgerId,
            ScheduleId = scheduleId,
            PeriodIndex = periodIndex,
            PeriodEndOn = periodEndOn,
            OpeningBookValue = openingBookValue,
            DepreciationAmount = depreciationAmount,
            ClosingBookValue = closingBookValue,
        };

    /// <summary>Soft-deletes the period row.</summary>
    internal void Delete(ulong? deletedBy = null) => MarkAsRemoved(deletedBy);

    private AssetDepreciationPeriod(Guid id, ulong? createdBy) : base(id, createdBy) { }
}