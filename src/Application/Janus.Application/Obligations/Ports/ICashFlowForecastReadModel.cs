using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Enums;

namespace Janus.Application.Obligations.Ports;

/// <summary>Read-side inputs for cash-flow forecast (OBL-11).</summary>
public interface ICashFlowForecastReadModel
{
    Task<decimal> GetOpeningLiquidBalanceFunctionalAsync(Guid ledgerId, CancellationToken cancellationToken);

    Task<IReadOnlyList<RecurringForecastRow>> ListPendingRecurringAsync(
        Guid ledgerId,
        DateOnly fromOn,
        DateOnly toOn,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<BudgetOverlayRow>> ListBudgetOverlayOutflowsAsync(
        Guid ledgerId,
        DateOnly fromOn,
        DateOnly toOn,
        CancellationToken cancellationToken);
}

/// <summary>Pending recurring occurrence joined with its rule.</summary>
public sealed record RecurringForecastRow(
    Guid OccurrenceId,
    Guid RuleId,
    string RuleName,
    LedgerTransactionKind TransactionKind,
    DateOnly ScheduledOn,
    decimal Amount,
    string CurrencyCode,
    ulong PrimaryAccountId,
    ulong CounterAccountId,
    decimal? ExchangeRate,
    bool PrimaryIsLiquid,
    bool CounterIsLiquid);

/// <summary>Planned budget outflow on period end (optional overlay).</summary>
public sealed record BudgetOverlayRow(Guid PeriodId, DateOnly EndOn, decimal PlannedOutflow, string CurrencyCode);