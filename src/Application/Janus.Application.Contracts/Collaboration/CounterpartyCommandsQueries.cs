using Common.Application.Cqrs.Abstractions.Commands;
using Common.Application.Cqrs.Abstractions.Queries;
using Janus.Application.Contracts.Collaboration.Enums;

namespace Janus.Application.Contracts.Collaboration;

public sealed record CreateLedgerCounterpartyCommand(Guid LedgerId, string DisplayName, Guid IdempotencyId)
    : ICommand<LedgerCounterpartyDto>;

public sealed record ListLedgerCounterpartiesQuery(Guid LedgerId)
    : IQuery<IReadOnlyList<LedgerCounterpartyDto>>;

public sealed record PostCounterpartyLoanEntryCommand(
    Guid LedgerId,
    Guid CounterpartyId,
    CounterpartyLoanEntryKindApi Kind,
    decimal Amount,
    string CurrencyCode,
    DateOnly OccurredOn,
    string? Memo,
    Guid? LedgerTransactionId,
    Guid IdempotencyId) : ICommand<CounterpartyLoanEntryDto>;

public sealed record ListCounterpartyLoanEntriesQuery(Guid LedgerId, Guid CounterpartyId)
    : IQuery<IReadOnlyList<CounterpartyLoanEntryDto>>;

public sealed record GetCounterpartyBalanceQuery(Guid LedgerId, Guid CounterpartyId)
    : IQuery<CounterpartyBalanceDto>;