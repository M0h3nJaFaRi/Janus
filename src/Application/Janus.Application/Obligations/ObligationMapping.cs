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
            cheque.ChequeBookId,
            cheque.ChequeLeafId,
            cheque.IssuedStatus is null ? null : (byte)cheque.IssuedStatus,
            cheque.ReceivedStatus is null ? null : (byte)cheque.ReceivedStatus,
            cheque.ClearedOn,
            cheque.JournalEntryId,
            cheque.LedgerTransactionId);

    public static PromissoryNoteDto ToPromissoryNoteDto(this Obligation obligation)
    {
        var note = obligation.PromissoryNote ?? throw new InvalidOperationException("Missing promissory-note details.");
        return new PromissoryNoteDto(
            obligation.Id,
            obligation.LedgerId,
            (byte)obligation.Direction,
            obligation.Title,
            obligation.Memo,
            obligation.ObligationAccountId,
            obligation.CurrencyCode,
            note.ToDetailsDto());
    }

    public static BankGuaranteeDto ToBankGuaranteeDto(this Obligation obligation)
    {
        var guarantee = obligation.BankGuarantee ?? throw new InvalidOperationException("Missing bank-guarantee details.");
        return new BankGuaranteeDto(
            obligation.Id,
            obligation.LedgerId,
            obligation.Title,
            obligation.Memo,
            obligation.ObligationAccountId,
            obligation.CurrencyCode,
            guarantee.ToDetailsDto());
    }

    private static PromissoryNoteDetailsDto ToDetailsDto(this ObligationPromissoryNote note) =>
        new(
            note.DueOn,
            note.Amount,
            note.CounterpartyName,
            note.SerialNumber,
            note.PayableStatus is null ? null : (byte)note.PayableStatus,
            note.ReceivableStatus is null ? null : (byte)note.ReceivableStatus,
            note.SettledOn,
            note.JournalEntryId,
            note.LedgerTransactionId);

    private static BankGuaranteeDetailsDto ToDetailsDto(this ObligationBankGuarantee guarantee) =>
        new(
            guarantee.Amount,
            guarantee.BeneficiaryName,
            guarantee.IssuingBankName,
            guarantee.ExpiresOn,
            guarantee.CollateralMemo,
            (byte)guarantee.Status,
            guarantee.ClosedOn);
}