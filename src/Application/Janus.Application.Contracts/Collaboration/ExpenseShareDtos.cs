namespace Janus.Application.Contracts.Collaboration;

public sealed record ExpenseShareParticipantInputDto(
    Guid CounterpartyId,
    int ShareNumerator,
    int ShareDenominator);

public sealed record ExpenseShareParticipantDto(
    Guid CounterpartyId,
    int ShareNumerator,
    int ShareDenominator,
    decimal OwedAmount,
    string CurrencyCode);

public sealed record LedgerExpenseShareDto(
    Guid Id,
    Guid LedgerId,
    string Title,
    decimal TotalAmount,
    string CurrencyCode,
    Guid PaidByCounterpartyId,
    DateOnly ExpenseOn,
    bool IsSettled,
    IReadOnlyList<ExpenseShareParticipantDto> Participants);

public sealed record ExpenseShareNetBalanceDto(Guid CounterpartyId, decimal NetAmount, string CurrencyCode);

public sealed record SettleUpTransferDto(
    Guid FromCounterpartyId,
    Guid ToCounterpartyId,
    decimal Amount,
    string CurrencyCode);

public sealed record LedgerExpenseSettlementDto(
    Guid Id,
    Guid FromCounterpartyId,
    Guid ToCounterpartyId,
    decimal Amount,
    string CurrencyCode,
    DateOnly SettledOn,
    string? Memo);