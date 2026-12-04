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

    public static IssuedChequeDto ToIssuedChequeDto(this Obligation obligation)
    {
        var cheque = obligation.Cheque ?? throw new InvalidOperationException("Missing cheque details.");
        return new IssuedChequeDto(
            obligation.Id,
            obligation.LedgerId,
            obligation.Title,
            obligation.Memo,
            obligation.ObligationAccountId,
            obligation.CurrencyCode,
            cheque.ToDetailsDto());
    }

    public static ReceivedChequeDto ToReceivedChequeDto(this Obligation obligation)
    {
        var cheque = obligation.Cheque ?? throw new InvalidOperationException("Missing cheque details.");
        return new ReceivedChequeDto(
            obligation.Id,
            obligation.LedgerId,
            obligation.Title,
            obligation.Memo,
            obligation.ObligationAccountId,
            obligation.CurrencyCode,
            cheque.ToDetailsDto());
    }

    private static ChequeDetailsDto ToDetailsDto(this ObligationCheque cheque) =>
        new(
            cheque.DueOn,
            cheque.Amount,
            cheque.SayadId,
            cheque.BankName,
            cheque.ChequeNumber,
            cheque.IssuedStatus is null ? null : (byte)cheque.IssuedStatus,
            cheque.ReceivedStatus is null ? null : (byte)cheque.ReceivedStatus,
            cheque.ClearedOn,
            cheque.JournalEntryId,
            cheque.LedgerTransactionId);
}