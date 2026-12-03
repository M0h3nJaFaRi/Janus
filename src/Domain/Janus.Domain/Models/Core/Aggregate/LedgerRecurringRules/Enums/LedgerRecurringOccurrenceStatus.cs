using System.ComponentModel;

namespace Janus.Domain.Models.Core.Aggregate.LedgerRecurringRules.Enums;

/// <summary>Materialization state for a scheduled occurrence.</summary>
public enum LedgerRecurringOccurrenceStatus : byte
{
    /// <summary>Awaiting scheduler or user action.</summary>
    [Description("در انتظار")]
    Pending = 0,

    /// <summary>Posted to the ledger.</summary>
    [Description("ثبت‌شده")]
    Posted = 1,

    /// <summary>Skipped by the user.</summary>
    [Description("رد‌شده")]
    Skipped = 2,
}