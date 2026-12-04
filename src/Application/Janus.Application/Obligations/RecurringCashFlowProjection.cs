using Janus.Application.Obligations.Ports;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Enums;
using Janus.Domain.Models.Core.Services;

namespace Janus.Application.Obligations;

internal static class RecurringCashFlowProjection
{
    public static CashFlowForecastMovement? ToMovement(
        RecurringForecastRow row,
        Func<decimal, string, decimal> toFunctional)
    {
        var functional = toFunctional(row.Amount, row.CurrencyCode);
        decimal? impact = row.TransactionKind switch
        {
            LedgerTransactionKind.Income when row.PrimaryIsLiquid => functional,
            LedgerTransactionKind.Expense when row.PrimaryIsLiquid => -functional,
            LedgerTransactionKind.Transfer when row.PrimaryIsLiquid => -functional,
            LedgerTransactionKind.Transfer when row.CounterIsLiquid => functional,
            _ => null,
        };

        if (impact is not { } signed)
            return null;

        return new CashFlowForecastMovement(
            row.OccurrenceId,
            CashFlowSourceKind.RecurringOccurrence,
            Direction: null,
            CashFlowCertainty.Probable,
            row.ScheduledOn,
            signed,
            row.RuleName);
    }
}