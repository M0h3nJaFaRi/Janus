using Janus.Domain.Models.Core.Aggregate.Obligations;
using Janus.Domain.Models.Core.Aggregate.Obligations.Entities;
using Janus.Domain.Models.Core.Aggregate.Obligations.Enums;

namespace Janus.Domain.Models.Core.Services;

/// <summary>Resolves reminder due anchors from a loaded obligation aggregate.</summary>
public static class ObligationDueAnchorResolver
{
    /// <summary>One anchor describes a future civil due date that can spawn reminders.</summary>
    public readonly record struct DueAnchor(Guid AnchorId, DateOnly DueOn);

    /// <summary>Returns active due anchors for the obligation specialization.</summary>
    public static IReadOnlyList<DueAnchor> Resolve(Obligation obligation)
    {
        ArgumentNullException.ThrowIfNull(obligation);

        return obligation.Kind switch
        {
            ObligationKind.InstallmentPlan => obligation.Installments
                .Where(i => i.Status is InstallmentStatus.Scheduled or InstallmentStatus.Due or InstallmentStatus.Overdue)
                .Select(i => new DueAnchor(i.Id, i.DueOn))
                .ToArray(),
            ObligationKind.IssuedCheque when obligation.Cheque is { } issued
                && issued.IssuedStatus is IssuedChequeStatus.Draft
                    or IssuedChequeStatus.Issued
                    or IssuedChequeStatus.Presented =>
                [new DueAnchor(obligation.Id, issued.DueOn)],
            ObligationKind.ReceivedCheque when obligation.Cheque is { } received
                && received.ReceivedStatus is ReceivedChequeStatus.Received or ReceivedChequeStatus.Deposited =>
                [new DueAnchor(obligation.Id, received.DueOn)],
            ObligationKind.PromissoryNote when obligation.PromissoryNote is { } note
                && IsPromissoryNoteActive(obligation.Direction, note) =>
                [new DueAnchor(obligation.Id, note.DueOn)],
            ObligationKind.UtilityBill when obligation.UtilityBill is { } bill
                && bill.Status is UtilityBillStatus.Registered or UtilityBillStatus.Due or UtilityBillStatus.Overdue =>
                [new DueAnchor(obligation.Id, bill.DueOn)],
            ObligationKind.Subscription when obligation.Subscription is { } sub
                && sub.Status is SubscriptionStatus.Active or SubscriptionStatus.BillingDue or SubscriptionStatus.Overdue =>
                [new DueAnchor(obligation.Id, sub.DueOn)],
            ObligationKind.InsurancePolicy when obligation.InsurancePolicy is { } policy
                && policy.Status is InsurancePolicyStatus.InForce or InsurancePolicyStatus.PremiumDue =>
                [new DueAnchor(obligation.Id, policy.PremiumDueOn)],
            _ => [],
        };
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