using Common.Application.Cqrs.Abstractions.Commands;
using Common.Application.Cqrs.Abstractions.Queries;

namespace Janus.Application.Contracts.Collaboration;

public sealed record CreateLedgerExpenseShareCommand(
    Guid LedgerId,
    string Title,
    decimal TotalAmount,
    string CurrencyCode,
    Guid PaidByCounterpartyId,
    DateOnly ExpenseOn,
    IReadOnlyList<ExpenseShareParticipantInputDto> Participants,
    Guid IdempotencyId) : ICommand<LedgerExpenseShareDto>;

public sealed record MarkLedgerExpenseShareSettledCommand(
    Guid LedgerId,
    Guid ExpenseShareId,
    Guid IdempotencyId) : ICommand<LedgerExpenseShareDto>;

public sealed record RecordLedgerExpenseSettlementCommand(
    Guid LedgerId,
    Guid FromCounterpartyId,
    Guid ToCounterpartyId,
    decimal Amount,
    string CurrencyCode,
    DateOnly SettledOn,
    string? Memo,
    Guid IdempotencyId) : ICommand<LedgerExpenseSettlementDto>;

public sealed record ListLedgerExpenseSharesQuery(Guid LedgerId, bool IncludeSettled = false)
    : IQuery<IReadOnlyList<LedgerExpenseShareDto>>;

public sealed record GetLedgerExpenseShareQuery(Guid LedgerId, Guid ExpenseShareId)
    : IQuery<LedgerExpenseShareDto>;

public sealed record GetExpenseShareSettleUpPlanQuery(Guid LedgerId, string CurrencyCode)
    : IQuery<IReadOnlyList<SettleUpTransferDto>>;

public sealed record ListLedgerExpenseSettlementsQuery(Guid LedgerId)
    : IQuery<IReadOnlyList<LedgerExpenseSettlementDto>>;