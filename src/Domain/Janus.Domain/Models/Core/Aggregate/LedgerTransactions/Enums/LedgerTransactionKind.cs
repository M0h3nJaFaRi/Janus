using System.ComponentModel;

namespace Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Enums;

/// <summary>
/// User-facing transaction kind (LED-02, LED-03).
/// </summary>
public enum LedgerTransactionKind : byte
{
  /// <summary>Money received into a liquid account.</summary>
  [Description("درآمد")]
  Income = 0,

  /// <summary>Money spent from a liquid account.</summary>
  [Description("هزینه")]
  Expense = 1,

  /// <summary>Movement between liquid accounts.</summary>
  [Description("انتقال")]
  Transfer = 2,
}