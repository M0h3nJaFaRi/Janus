using Janus.Application.Contracts.LedgerTransactions;
using Janus.Application.Contracts.LedgerTransactions.Enums;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions;

namespace Janus.Application.LedgerTransactions;

internal static class LedgerTransactionMapping
{
  public static LedgerTransactionDto ToDto(this LedgerTransaction transaction) =>
    new(
      transaction.Id,
      transaction.LedgerId,
      (LedgerTransactionKindApi)transaction.Kind,
      transaction.JournalEntryId,
      transaction.OccurredOn,
      transaction.Amount,
      transaction.CurrencyCode,
      transaction.PrimaryAccountId,
      transaction.CounterAccountId,
      transaction.Memo,
      transaction.ProjectId);
}