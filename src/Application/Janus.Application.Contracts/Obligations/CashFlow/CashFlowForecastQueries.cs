using Common.Application.Cqrs.Abstractions.Queries;

namespace Janus.Application.Contracts.Obligations.CashFlow;

/// <summary>OBL-11 cash-flow forecast for a ledger.</summary>
public sealed record GetCashFlowForecastQuery(
    Guid LedgerId,
    DateOnly? AsOfOn,
    int? HorizonDays,
    bool IncludeBudgetOverlay) : IQuery<CashFlowForecastDto>;

/// <summary>OBL-12 رأس‌گیری for open cheques on a ledger.</summary>
public sealed record GetLedgerChequesRasGiriQuery(Guid LedgerId, DateOnly? ReferenceOn) : IQuery<RasGiriResultDto>;

/// <summary>OBL-12 رأس‌گیری for explicitly selected obligations (must be open cheques).</summary>
public sealed record GetObligationsRasGiriQuery(
    Guid LedgerId,
    DateOnly ReferenceOn,
    IReadOnlyList<Guid> ObligationIds) : IQuery<RasGiriResultDto>;