using Janus.Application.Contracts.Obligations;
using Janus.Domain.Models.Core.Aggregate.Obligations;
using Janus.Domain.Models.Core.Aggregate.Obligations.Entities;

namespace Janus.Application.Obligations;

internal static class ObligationMapping
{
    public static InstallmentPlanDto ToInstallmentPlanDto(this Obligation obligation) =>
        new(
            obligation.Id,
            obligation.LedgerId,
            (byte)obligation.Direction,
            obligation.Title,
            obligation.Memo,
            obligation.ObligationAccountId,
            obligation.CurrencyCode,
            obligation.Installments.OrderBy(i => i.SequenceNumber).Select(i => i.ToDto()).ToArray());

    private static InstallmentPlanInstallmentDto ToDto(this ObligationInstallment installment) =>
        new(
            installment.Id,
            installment.SequenceNumber,
            installment.DueOn,
            installment.Amount,
            (byte)installment.Status,
            installment.PaidOn,
            installment.JournalEntryId,
            installment.LedgerTransactionId);
}