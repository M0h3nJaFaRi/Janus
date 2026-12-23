using Janus.Application.Contracts.Collaboration.Enums;

namespace Janus.Application.Contracts.Collaboration;

public sealed record LedgerCounterpartyDto(Guid Id, Guid LedgerId, string DisplayName);

public sealed record CounterpartyLoanEntryDto(
    Guid Id,
    Guid LedgerId,
    Guid CounterpartyId,
    CounterpartyLoanEntryKindApi Kind,
    decimal Amount,
    string CurrencyCode,
    DateOnly OccurredOn,
    string? Memo,
    Guid? LedgerTransactionId);

public sealed record CounterpartyCurrencyBalanceDto(
    string CurrencyCode,
    decimal ReceivableBalance,
    decimal PayableBalance,
    decimal NetReceivable);

public sealed record CounterpartyBalanceDto(
    Guid CounterpartyId,
    IReadOnlyList<CounterpartyCurrencyBalanceDto> ByCurrency);