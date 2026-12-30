using Janus.Application.Contracts.Collaboration;
using Janus.Domain.Models.Core.Aggregate.ExpenseShares;

namespace Janus.Application.Collaboration;

internal static class ExpenseShareMapping
{
    public static LedgerExpenseShareDto ToDto(this LedgerExpenseShare row) =>
        new(
            row.Id,
            row.LedgerId,
            row.Title,
            row.TotalAmount.Amount,
            row.TotalAmount.Currency.Value,
            row.PaidByCounterpartyId,
            row.ExpenseOn,
            row.IsSettled,
            row.Participants.Select(p => new ExpenseShareParticipantDto(
                p.CounterpartyId,
                p.ShareNumerator,
                p.ShareDenominator,
                p.OwedAmount.Amount,
                p.OwedAmount.Currency.Value)).ToList());

    public static LedgerExpenseSettlementDto ToDto(this LedgerExpenseSettlement row) =>
        new(
            row.Id,
            row.FromCounterpartyId,
            row.ToCounterpartyId,
            row.Amount.Amount,
            row.Amount.Currency.Value,
            row.SettledOn,
            row.Memo);
}