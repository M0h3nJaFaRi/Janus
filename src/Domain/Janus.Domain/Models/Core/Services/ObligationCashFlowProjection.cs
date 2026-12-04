using Janus.Domain.Models.Core.Aggregate.Obligations;
using Janus.Domain.Models.Core.Aggregate.Obligations.Entities;
using Janus.Domain.Models.Core.Aggregate.Obligations.Enums;

namespace Janus.Domain.Models.Core.Services;

/// <summary>Builds certain future cash movements from loaded obligation aggregates.</summary>
public static class ObligationCashFlowProjection
{
    /// <summary>Returns certain obligation-sourced movements within the inclusive horizon.</summary>
    public static IReadOnlyList<CashFlowForecastMovement> Resolve(
        Obligation obligation,
        DateOnly asOfOn,
        DateOnly horizonEndOn,
        Func<decimal, string, decimal> toFunctional)
    {
        ArgumentNullException.ThrowIfNull(obligation);
        ArgumentNullException.ThrowIfNull(toFunctional);

        var list = new List<CashFlowForecastMovement>();

        switch (obligation.Kind)
        {
            case ObligationKind.InstallmentPlan:
                foreach (var line in obligation.Installments)
                {
                    if (line.Status is not (InstallmentStatus.Scheduled or InstallmentStatus.Due or InstallmentStatus.Overdue))
                        continue;

                    TryAdd(list, obligation, line.Id, CashFlowSourceKind.ObligationInstallment, line.DueOn, line.Amount,
                        asOfOn, horizonEndOn, toFunctional, line.SequenceNumber.ToString());
                }

                break;

            case ObligationKind.IssuedCheque when obligation.Cheque is { } issued
                && issued.IssuedStatus is IssuedChequeStatus.Draft
                    or IssuedChequeStatus.Issued
                    or IssuedChequeStatus.Presented:
                TryAdd(list, obligation, obligation.Id, CashFlowSourceKind.ObligationSingleDue, issued.DueOn, issued.Amount,
                    asOfOn, horizonEndOn, toFunctional, obligation.Title);
                break;

            case ObligationKind.ReceivedCheque when obligation.Cheque is { } received
                && received.ReceivedStatus is ReceivedChequeStatus.Received or ReceivedChequeStatus.Deposited:
                TryAdd(list, obligation, obligation.Id, CashFlowSourceKind.ObligationSingleDue, received.DueOn, received.Amount,
                    asOfOn, horizonEndOn, toFunctional, obligation.Title);
                break;

            case ObligationKind.PromissoryNote when obligation.PromissoryNote is { } note
                && IsPromissoryNoteActive(obligation.Direction, note):
                TryAdd(list, obligation, obligation.Id, CashFlowSourceKind.ObligationSingleDue, note.DueOn, note.Amount,
                    asOfOn, horizonEndOn, toFunctional, obligation.Title);
                break;

            case ObligationKind.UtilityBill when obligation.UtilityBill is { } bill
                && bill.Status is UtilityBillStatus.Registered or UtilityBillStatus.Due or UtilityBillStatus.Overdue:
                TryAdd(list, obligation, obligation.Id, CashFlowSourceKind.ObligationSingleDue, bill.DueOn, bill.Amount,
                    asOfOn, horizonEndOn, toFunctional, obligation.Title);
                break;

            case ObligationKind.Subscription when obligation.Subscription is { } sub
                && sub.Status is SubscriptionStatus.Active or SubscriptionStatus.BillingDue or SubscriptionStatus.Overdue:
                TryAdd(list, obligation, obligation.Id, CashFlowSourceKind.ObligationSingleDue, sub.DueOn, sub.Amount,
                    asOfOn, horizonEndOn, toFunctional, obligation.Title);
                break;

            case ObligationKind.InsurancePolicy when obligation.InsurancePolicy is { } policy
                && policy.Status is InsurancePolicyStatus.InForce or InsurancePolicyStatus.PremiumDue:
                TryAdd(list, obligation, obligation.Id, CashFlowSourceKind.ObligationSingleDue, policy.PremiumDueOn, policy.PremiumAmount,
                    asOfOn, horizonEndOn, toFunctional, obligation.Title);
                break;
        }

        return list;
    }

    /// <summary>Cheque lines eligible for رأس‌گیری.</summary>
    public static IReadOnlyList<RasGiriCalculator.RasGiriItem> RasGiriItems(Obligation obligation)
    {
        ArgumentNullException.ThrowIfNull(obligation);

        if (obligation.Cheque is not { } cheque)
            return [];

        return obligation.Kind switch
        {
            ObligationKind.IssuedCheque when cheque.IssuedStatus is IssuedChequeStatus.Draft
                or IssuedChequeStatus.Issued
                or IssuedChequeStatus.Presented =>
                [new RasGiriCalculator.RasGiriItem(obligation.Id, cheque.DueOn, cheque.Amount)],
            ObligationKind.ReceivedCheque when cheque.ReceivedStatus is ReceivedChequeStatus.Received
                or ReceivedChequeStatus.Deposited =>
                [new RasGiriCalculator.RasGiriItem(obligation.Id, cheque.DueOn, cheque.Amount)],
            _ => [],
        };
    }

    private static void TryAdd(
        List<CashFlowForecastMovement> list,
        Obligation obligation,
        Guid sourceId,
        CashFlowSourceKind kind,
        DateOnly dueOn,
        decimal amount,
        DateOnly asOfOn,
        DateOnly horizonEndOn,
        Func<decimal, string, decimal> toFunctional,
        string? label)
    {
        if (dueOn < asOfOn || dueOn > horizonEndOn)
            return;

        var functional = toFunctional(amount, obligation.CurrencyCode);
        var signed = obligation.Direction == ObligationDirection.Payable ? -functional : functional;

        list.Add(new CashFlowForecastMovement(
            sourceId,
            kind,
            obligation.Direction,
            CashFlowCertainty.Certain,
            dueOn,
            signed,
            label));
    }

    private static bool IsPromissoryNoteActive(ObligationDirection direction, ObligationPromissoryNote note)
    {
        if (direction == ObligationDirection.Payable)
        {
            return note.PayableStatus is PayablePromissoryNoteStatus.Draft
                or PayablePromissoryNoteStatus.Issued
                or PayablePromissoryNoteStatus.Due;
        }

        return note.ReceivableStatus is ReceivablePromissoryNoteStatus.Received or ReceivablePromissoryNoteStatus.Due;
    }
}