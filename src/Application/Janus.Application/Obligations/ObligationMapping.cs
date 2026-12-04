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
            obligation.Direction.ToApi(),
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
            installment.Status.ToApi(),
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
            cheque.IssuedStatus is { } issued ? issued.ToApi() : null,
            cheque.ReceivedStatus is { } received ? received.ToApi() : null,
            cheque.ClearedOn,
            cheque.JournalEntryId,
            cheque.LedgerTransactionId);

    public static PromissoryNoteDto ToPromissoryNoteDto(this Obligation obligation)
    {
        var note = obligation.PromissoryNote ?? throw new InvalidOperationException("Missing promissory-note details.");
        return new PromissoryNoteDto(
            obligation.Id,
            obligation.LedgerId,
            obligation.Direction.ToApi(),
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
            note.PayableStatus is { } payable ? payable.ToApi() : null,
            note.ReceivableStatus is { } receivable ? receivable.ToApi() : null,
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
            guarantee.Status.ToApi(),
            guarantee.ClosedOn);

    public static UtilityBillDto ToUtilityBillDto(this Obligation obligation)
    {
        var bill = obligation.UtilityBill ?? throw new InvalidOperationException("Missing utility-bill details.");
        return new UtilityBillDto(
            obligation.Id,
            obligation.LedgerId,
            obligation.Title,
            obligation.Memo,
            obligation.ObligationAccountId,
            obligation.CurrencyCode,
            new UtilityBillDetailsDto(
                bill.ProviderName,
                bill.BillId,
                bill.PaymentId,
                bill.DueOn,
                bill.Amount,
                bill.Status.ToApi(),
                bill.PaidOn,
                bill.JournalEntryId,
                bill.LedgerTransactionId));
    }

    public static SubscriptionDto ToSubscriptionDto(this Obligation obligation)
    {
        var subscription = obligation.Subscription ?? throw new InvalidOperationException("Missing subscription details.");
        return new SubscriptionDto(
            obligation.Id,
            obligation.LedgerId,
            obligation.Title,
            obligation.Memo,
            obligation.ObligationAccountId,
            obligation.CurrencyCode,
            new SubscriptionDetailsDto(
                subscription.ProviderName,
                subscription.BillingIntervalDays,
                subscription.DueOn,
                subscription.Amount,
                subscription.Status.ToApi(),
                subscription.PaidOn,
                subscription.JournalEntryId,
                subscription.LedgerTransactionId));
    }

    public static InsurancePolicyDto ToInsurancePolicyDto(this Obligation obligation)
    {
        var policy = obligation.InsurancePolicy ?? throw new InvalidOperationException("Missing insurance policy details.");
        return new InsurancePolicyDto(
            obligation.Id,
            obligation.LedgerId,
            obligation.Title,
            obligation.Memo,
            obligation.ObligationAccountId,
            obligation.CurrencyCode,
            new InsurancePolicyDetailsDto(
                policy.InsurerName,
                policy.PolicyNumber,
                policy.CoverageEndsOn,
                policy.PremiumDueOn,
                policy.PremiumAmount,
                policy.Status.ToApi(),
                policy.PaidOn,
                policy.ClosedOn,
                policy.JournalEntryId,
                policy.LedgerTransactionId));
    }
}