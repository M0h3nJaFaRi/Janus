using Janus.Application.Contracts.Collaboration;
using Janus.Application.Contracts.Collaboration.Enums;
using Janus.Domain.Models.Core.Aggregate.Counterparties;
using Janus.Domain.Models.Core.Aggregate.Counterparties.Enums;

namespace Janus.Application.Collaboration;

internal static class CounterpartyMapping
{
    public static LedgerCounterpartyDto ToDto(this LedgerCounterparty row) =>
        new(row.Id, row.LedgerId, row.DisplayName);

    public static CounterpartyLoanEntryDto ToDto(this CounterpartyLoanEntry row) =>
        new(
            row.Id,
            row.LedgerId,
            row.CounterpartyId,
            (CounterpartyLoanEntryKindApi)row.Kind,
            row.Amount.Amount,
            row.Amount.Currency.Value,
            row.OccurredOn,
            row.Memo,
            row.LedgerTransactionId);

    public static CounterpartyLoanEntryKind ToDomain(this CounterpartyLoanEntryKindApi kind) =>
        (CounterpartyLoanEntryKind)kind;
}