using Common.Domain.Collections;
using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.Obligations.Entities;
using Janus.Domain.Models.Core.Aggregate.Obligations.Enums;
using Janus.Domain.Models.Core.Aggregate.Obligations.Events;

namespace Janus.Domain.Models.Core.Aggregate.Obligations;

/// <summary>Ledger-scoped payment commitment (installment plan in M3 B1).</summary>
public sealed class Obligation : AggregateRoot<Guid>, ILedgerScoped
{
    private readonly DomainCollection<ObligationInstallment> _installments;
    private ObligationCheque? _cheque;
    private ObligationPromissoryNote? _promissoryNote;
    private ObligationBankGuarantee? _bankGuarantee;
    private ObligationUtilityBill? _utilityBill;
    private ObligationSubscription? _subscription;
    private ObligationInsurancePolicy? _insurancePolicy;

    private Obligation()
    {
        _installments = new DomainCollection<ObligationInstallment>();
        Title = null!;
        CurrencyCode = null!;
    }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>Specialization discriminator.</summary>
    public ObligationKind Kind { get; private set; }

    /// <summary>Payable vs receivable cash direction.</summary>
    public ObligationDirection Direction { get; private set; }

    /// <summary>User-visible title.</summary>
    public string Title { get; private set; }

    /// <summary>Optional notes.</summary>
    public string? Memo { get; private set; }

    /// <summary>Chart account tracking open obligation balance.</summary>
    public ulong ObligationAccountId { get; private set; }

    /// <summary>ISO 4217 currency for installment amounts.</summary>
    public string CurrencyCode { get; private set; }

    /// <summary>Installment lines ordered by sequence.</summary>
    public IReadOnlyList<ObligationInstallment> Installments => _installments;

    /// <summary>Cheque details when kind is issued or received cheque.</summary>
    public ObligationCheque? Cheque => _cheque;

    /// <summary>Promissory-note details when kind is promissory note.</summary>
    public ObligationPromissoryNote? PromissoryNote => _promissoryNote;

    /// <summary>Bank-guarantee details when kind is bank guarantee.</summary>
    public ObligationBankGuarantee? BankGuarantee => _bankGuarantee;

    /// <summary>Utility-bill details when kind is utility bill.</summary>
    public ObligationUtilityBill? UtilityBill => _utilityBill;

    /// <summary>Subscription details when kind is subscription.</summary>
    public ObligationSubscription? Subscription => _subscription;

    /// <summary>Insurance policy details when kind is insurance.</summary>
    public ObligationInsurancePolicy? InsurancePolicy => _insurancePolicy;

    /// <summary>Creates an installment-plan obligation with an initial schedule.</summary>
    public static Obligation CreateInstallmentPlan(
        Guid id,
        Guid ledgerId,
        ObligationDirection direction,
        string title,
        ulong obligationAccountId,
        string currencyCode,
        IReadOnlyList<(DateOnly DueOn, decimal Amount)> schedule,
        string? memo = null,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title is required.", nameof(title));

        if (schedule is null || schedule.Count == 0)
            throw new ArgumentException("At least one installment is required.", nameof(schedule));

        var code = currencyCode.Trim().ToUpperInvariant();
        if (code.Length != 3)
            throw new ArgumentException("Currency code must be ISO 4217.", nameof(currencyCode));

        var at = DomainEventTiming.Resolve(occurredAtUtc);
        var obligation = new Obligation(id, createdBy)
            .SetLedgerId(ledgerId)
            .SetKind(ObligationKind.InstallmentPlan)
            .SetDirection(direction)
            .SetTitle(title)
            .SetMemo(memo)
            .SetObligationAccountId(obligationAccountId)
            .SetCurrencyCode(currencyCode);

        var sequence = 1;
        foreach (var (dueOn, amount) in schedule)
        {
            var lineId = Guid.CreateVersion7();
            var line = ObligationInstallment.CreateScheduled(
                lineId,
                ledgerId,
                obligation.Id,
                sequence++,
                dueOn,
                amount,
                createdBy,
                at);
            obligation._installments.Add(line);
            foreach (var ev in line.CollectAndClearDomainEvents())
                obligation.RaiseDomainEvent(ev);
        }

        obligation.RaiseDomainEvent(new ObligationCreatedEvent(ledgerId, obligation.Id, ObligationKind.InstallmentPlan, direction, at));
        return obligation;
    }

    /// <summary>Creates a payable issued cheque obligation in draft.</summary>
    public static Obligation CreateIssuedCheque(
        Guid id,
        Guid ledgerId,
        string title,
        ulong obligationAccountId,
        string currencyCode,
        DateOnly dueOn,
        decimal amount,
        string? sayadId = null,
        string? bankName = null,
        string? chequeNumber = null,
        Guid? chequeBookId = null,
        Guid? chequeLeafId = null,
        string? memo = null,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        var obligation = CreateSpecializedRoot(
            id,
            ledgerId,
            ObligationKind.IssuedCheque,
            ObligationDirection.Payable,
            title,
            obligationAccountId,
            currencyCode,
            memo,
            createdBy,
            occurredAtUtc);

        var cheque = ObligationCheque.CreateIssuedDraft(
            obligation.Id,
            ledgerId,
            dueOn,
            amount,
            sayadId,
            bankName,
            chequeNumber,
            chequeBookId,
            chequeLeafId,
            createdBy,
            occurredAtUtc);
        obligation.AttachCheque(cheque, occurredAtUtc);
        return obligation;
    }

    /// <summary>Creates a receivable cheque obligation in received status.</summary>
    public static Obligation CreateReceivedCheque(
        Guid id,
        Guid ledgerId,
        string title,
        ulong obligationAccountId,
        string currencyCode,
        DateOnly dueOn,
        decimal amount,
        string? sayadId = null,
        string? bankName = null,
        string? chequeNumber = null,
        string? memo = null,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        var obligation = CreateSpecializedRoot(
            id,
            ledgerId,
            ObligationKind.ReceivedCheque,
            ObligationDirection.Receivable,
            title,
            obligationAccountId,
            currencyCode,
            memo,
            createdBy,
            occurredAtUtc);

        var cheque = ObligationCheque.CreateReceived(
            obligation.Id,
            ledgerId,
            dueOn,
            amount,
            sayadId,
            bankName,
            chequeNumber,
            createdBy,
            occurredAtUtc);
        obligation.AttachCheque(cheque, occurredAtUtc);
        return obligation;
    }

    /// <summary>Marks an issued cheque as issued to payee.</summary>
    public void IssueCheque(DateTimeOffset occurredAtUtc = default) =>
        MutateIssuedCheque(c => c.TransitionIssued(IssuedChequeStatus.Issued, occurredAtUtc), occurredAtUtc);

    /// <summary>Marks an issued cheque as presented to the bank.</summary>
    public void PresentIssuedCheque(DateTimeOffset occurredAtUtc = default) =>
        MutateIssuedCheque(c => c.TransitionIssued(IssuedChequeStatus.Presented, occurredAtUtc), occurredAtUtc);

    /// <summary>Marks an issued cheque as bounced.</summary>
    public void BounceIssuedCheque(DateTimeOffset occurredAtUtc = default) =>
        MutateIssuedCheque(c => c.TransitionIssued(IssuedChequeStatus.Bounced, occurredAtUtc), occurredAtUtc);

    /// <summary>Void an issued cheque.</summary>
    public void CancelIssuedCheque(DateTimeOffset occurredAtUtc = default) =>
        MutateIssuedCheque(c => c.TransitionIssued(IssuedChequeStatus.Cancelled, occurredAtUtc), occurredAtUtc);

    /// <summary>Clears an issued cheque with ledger links.</summary>
    public void ClearIssuedCheque(
        DateOnly clearedOn,
        Guid journalEntryId,
        Guid ledgerTransactionId,
        DateTimeOffset occurredAtUtc = default) =>
        MutateIssuedCheque(
            c => c.RecordClearance(clearedOn, journalEntryId, ledgerTransactionId, occurredAtUtc),
            occurredAtUtc);

    /// <summary>Deposits a received cheque at the bank.</summary>
    public void DepositReceivedCheque(DateTimeOffset occurredAtUtc = default) =>
        MutateReceivedCheque(c => c.TransitionReceived(ReceivedChequeStatus.Deposited, occurredAtUtc), occurredAtUtc);

    /// <summary>Endorses a received cheque to a third party.</summary>
    public void EndorseReceivedCheque(DateTimeOffset occurredAtUtc = default) =>
        MutateReceivedCheque(c => c.TransitionReceived(ReceivedChequeStatus.Endorsed, occurredAtUtc), occurredAtUtc);

    /// <summary>Returns a received cheque to the payer.</summary>
    public void ReturnReceivedCheque(DateTimeOffset occurredAtUtc = default) =>
        MutateReceivedCheque(c => c.TransitionReceived(ReceivedChequeStatus.Returned, occurredAtUtc), occurredAtUtc);

    /// <summary>Marks a received cheque as bounced.</summary>
    public void BounceReceivedCheque(DateTimeOffset occurredAtUtc = default) =>
        MutateReceivedCheque(c => c.TransitionReceived(ReceivedChequeStatus.Bounced, occurredAtUtc), occurredAtUtc);

    /// <summary>Clears a received cheque with ledger links.</summary>
    public void ClearReceivedCheque(
        DateOnly clearedOn,
        Guid journalEntryId,
        Guid ledgerTransactionId,
        DateTimeOffset occurredAtUtc = default) =>
        MutateReceivedCheque(
            c => c.RecordClearance(clearedOn, journalEntryId, ledgerTransactionId, occurredAtUtc),
            occurredAtUtc);

    /// <summary>Creates a payable promissory-note obligation in draft.</summary>
    public static Obligation CreatePayablePromissoryNote(
        Guid id,
        Guid ledgerId,
        string title,
        ulong obligationAccountId,
        string currencyCode,
        DateOnly dueOn,
        decimal amount,
        string counterpartyName,
        string? serialNumber = null,
        string? memo = null,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        var obligation = CreateSpecializedRoot(
            id,
            ledgerId,
            ObligationKind.PromissoryNote,
            ObligationDirection.Payable,
            title,
            obligationAccountId,
            currencyCode,
            memo,
            createdBy,
            occurredAtUtc);

        var note = ObligationPromissoryNote.CreatePayableDraft(
            obligation.Id,
            ledgerId,
            dueOn,
            amount,
            counterpartyName,
            serialNumber,
            createdBy,
            occurredAtUtc);
        obligation.AttachPromissoryNote(note);
        return obligation;
    }

    /// <summary>Creates a receivable promissory-note obligation.</summary>
    public static Obligation CreateReceivablePromissoryNote(
        Guid id,
        Guid ledgerId,
        string title,
        ulong obligationAccountId,
        string currencyCode,
        DateOnly dueOn,
        decimal amount,
        string counterpartyName,
        string? serialNumber = null,
        string? memo = null,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        var obligation = CreateSpecializedRoot(
            id,
            ledgerId,
            ObligationKind.PromissoryNote,
            ObligationDirection.Receivable,
            title,
            obligationAccountId,
            currencyCode,
            memo,
            createdBy,
            occurredAtUtc);

        var note = ObligationPromissoryNote.CreateReceivable(
            obligation.Id,
            ledgerId,
            dueOn,
            amount,
            counterpartyName,
            serialNumber,
            createdBy,
            occurredAtUtc);
        obligation.AttachPromissoryNote(note);
        return obligation;
    }

    /// <summary>Creates a bank-guarantee obligation in issued status.</summary>
    public static Obligation CreateBankGuarantee(
        Guid id,
        Guid ledgerId,
        string title,
        ulong obligationAccountId,
        string currencyCode,
        decimal amount,
        string beneficiaryName,
        string issuingBankName,
        DateOnly expiresOn,
        string? collateralMemo = null,
        string? memo = null,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        var obligation = CreateSpecializedRoot(
            id,
            ledgerId,
            ObligationKind.BankGuarantee,
            ObligationDirection.Payable,
            title,
            obligationAccountId,
            currencyCode,
            memo,
            createdBy,
            occurredAtUtc);

        var guarantee = ObligationBankGuarantee.CreateIssued(
            obligation.Id,
            ledgerId,
            amount,
            beneficiaryName,
            issuingBankName,
            expiresOn,
            collateralMemo,
            createdBy,
            occurredAtUtc);
        obligation.AttachBankGuarantee(guarantee);
        return obligation;
    }

    /// <summary>Issues a payable promissory note to counterparty.</summary>
    public void IssuePayablePromissoryNote(DateTimeOffset occurredAtUtc = default) =>
        MutatePayablePromissoryNote(n => n.TransitionPayable(PayablePromissoryNoteStatus.Issued, occurredAtUtc), occurredAtUtc);

    /// <summary>Marks a payable promissory note as due.</summary>
    public void MarkPayablePromissoryNoteDue(DateTimeOffset occurredAtUtc = default) =>
        MutatePayablePromissoryNote(n => n.TransitionPayable(PayablePromissoryNoteStatus.Due, occurredAtUtc), occurredAtUtc);

    /// <summary>Defaults a payable promissory note.</summary>
    public void DefaultPayablePromissoryNote(DateTimeOffset occurredAtUtc = default) =>
        MutatePayablePromissoryNote(n => n.TransitionPayable(PayablePromissoryNoteStatus.Defaulted, occurredAtUtc), occurredAtUtc);

    /// <summary>Cancels a payable promissory note.</summary>
    public void CancelPayablePromissoryNote(DateTimeOffset occurredAtUtc = default) =>
        MutatePayablePromissoryNote(n => n.TransitionPayable(PayablePromissoryNoteStatus.Cancelled, occurredAtUtc), occurredAtUtc);

    /// <summary>Settles a payable promissory note with ledger links.</summary>
    public void SettlePayablePromissoryNote(
        DateOnly settledOn,
        Guid journalEntryId,
        Guid ledgerTransactionId,
        DateTimeOffset occurredAtUtc = default) =>
        MutatePayablePromissoryNote(
            n => n.RecordSettlement(settledOn, journalEntryId, ledgerTransactionId, payable: true, occurredAtUtc),
            occurredAtUtc);

    /// <summary>Marks a receivable promissory note as due.</summary>
    public void MarkReceivablePromissoryNoteDue(DateTimeOffset occurredAtUtc = default) =>
        MutateReceivablePromissoryNote(n => n.TransitionReceivable(ReceivablePromissoryNoteStatus.Due, occurredAtUtc), occurredAtUtc);

    /// <summary>Defaults a receivable promissory note.</summary>
    public void DefaultReceivablePromissoryNote(DateTimeOffset occurredAtUtc = default) =>
        MutateReceivablePromissoryNote(n => n.TransitionReceivable(ReceivablePromissoryNoteStatus.Defaulted, occurredAtUtc), occurredAtUtc);

    /// <summary>Returns a receivable promissory note to counterparty.</summary>
    public void ReturnReceivablePromissoryNote(DateTimeOffset occurredAtUtc = default) =>
        MutateReceivablePromissoryNote(n => n.TransitionReceivable(ReceivablePromissoryNoteStatus.Returned, occurredAtUtc), occurredAtUtc);

    /// <summary>Collects a receivable promissory note with ledger links.</summary>
    public void CollectReceivablePromissoryNote(
        DateOnly settledOn,
        Guid journalEntryId,
        Guid ledgerTransactionId,
        DateTimeOffset occurredAtUtc = default) =>
        MutateReceivablePromissoryNote(
            n => n.RecordSettlement(settledOn, journalEntryId, ledgerTransactionId, payable: false, occurredAtUtc),
            occurredAtUtc);

    /// <summary>Activates a bank guarantee.</summary>
    public void ActivateBankGuarantee(DateTimeOffset occurredAtUtc = default) =>
        MutateBankGuarantee(g => g.TransitionTo(BankGuaranteeStatus.Active, closedOn: null, occurredAtUtc), occurredAtUtc);

    /// <summary>Expires a bank guarantee.</summary>
    public void ExpireBankGuarantee(DateOnly expiredOn, DateTimeOffset occurredAtUtc = default) =>
        MutateBankGuarantee(g => g.TransitionTo(BankGuaranteeStatus.Expired, expiredOn, occurredAtUtc), occurredAtUtc);

    /// <summary>Releases a bank guarantee.</summary>
    public void ReleaseBankGuarantee(DateOnly releasedOn, DateTimeOffset occurredAtUtc = default) =>
        MutateBankGuarantee(g => g.TransitionTo(BankGuaranteeStatus.Released, releasedOn, occurredAtUtc), occurredAtUtc);

    /// <summary>Creates a utility-bill obligation in registered status.</summary>
    public static Obligation CreateUtilityBill(
        Guid id,
        Guid ledgerId,
        string title,
        ulong obligationAccountId,
        string currencyCode,
        string providerName,
        string billId,
        string paymentId,
        DateOnly dueOn,
        decimal amount,
        string? memo = null,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        var obligation = CreateSpecializedRoot(
            id,
            ledgerId,
            ObligationKind.UtilityBill,
            ObligationDirection.Payable,
            title,
            obligationAccountId,
            currencyCode,
            memo,
            createdBy,
            occurredAtUtc);

        var bill = ObligationUtilityBill.CreateRegistered(
            obligation.Id,
            ledgerId,
            providerName,
            billId,
            paymentId,
            dueOn,
            amount,
            createdBy,
            occurredAtUtc);
        obligation.AttachUtilityBill(bill);
        return obligation;
    }

    /// <summary>Creates a subscription obligation in active status.</summary>
    public static Obligation CreateSubscription(
        Guid id,
        Guid ledgerId,
        string title,
        ulong obligationAccountId,
        string currencyCode,
        string providerName,
        ushort billingIntervalDays,
        DateOnly dueOn,
        decimal amount,
        string? memo = null,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        var obligation = CreateSpecializedRoot(
            id,
            ledgerId,
            ObligationKind.Subscription,
            ObligationDirection.Payable,
            title,
            obligationAccountId,
            currencyCode,
            memo,
            createdBy,
            occurredAtUtc);

        var subscription = ObligationSubscription.CreateActive(
            obligation.Id,
            ledgerId,
            providerName,
            billingIntervalDays,
            dueOn,
            amount,
            createdBy,
            occurredAtUtc);
        obligation.AttachSubscription(subscription);
        return obligation;
    }

    /// <summary>Creates an insurance-policy obligation in force.</summary>
    public static Obligation CreateInsurancePolicy(
        Guid id,
        Guid ledgerId,
        string title,
        ulong obligationAccountId,
        string currencyCode,
        string insurerName,
        string policyNumber,
        DateOnly coverageEndsOn,
        DateOnly premiumDueOn,
        decimal premiumAmount,
        string? memo = null,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        var obligation = CreateSpecializedRoot(
            id,
            ledgerId,
            ObligationKind.InsurancePolicy,
            ObligationDirection.Payable,
            title,
            obligationAccountId,
            currencyCode,
            memo,
            createdBy,
            occurredAtUtc);

        var policy = ObligationInsurancePolicy.CreateInForce(
            obligation.Id,
            ledgerId,
            insurerName,
            policyNumber,
            coverageEndsOn,
            premiumDueOn,
            premiumAmount,
            createdBy,
            occurredAtUtc);
        obligation.AttachInsurancePolicy(policy);
        return obligation;
    }

    /// <summary>Marks a utility bill as due.</summary>
    public void MarkUtilityBillDue(DateTimeOffset occurredAtUtc = default) =>
        MutateUtilityBill(b => b.TransitionTo(UtilityBillStatus.Due, occurredAtUtc), occurredAtUtc);

    /// <summary>Marks a utility bill as overdue.</summary>
    public void MarkUtilityBillOverdue(DateTimeOffset occurredAtUtc = default) =>
        MutateUtilityBill(b => b.TransitionTo(UtilityBillStatus.Overdue, occurredAtUtc), occurredAtUtc);

    /// <summary>Cancels a utility bill.</summary>
    public void CancelUtilityBill(DateTimeOffset occurredAtUtc = default) =>
        MutateUtilityBill(b => b.TransitionTo(UtilityBillStatus.Cancelled, occurredAtUtc), occurredAtUtc);

    /// <summary>Pays a utility bill with ledger links.</summary>
    public void PayUtilityBill(
        DateOnly paidOn,
        Guid journalEntryId,
        Guid ledgerTransactionId,
        DateTimeOffset occurredAtUtc = default) =>
        MutateUtilityBill(
            b => b.RecordPayment(paidOn, journalEntryId, ledgerTransactionId, occurredAtUtc),
            occurredAtUtc);

    /// <summary>Marks subscription billing as due.</summary>
    public void MarkSubscriptionBillingDue(DateTimeOffset occurredAtUtc = default) =>
        MutateSubscription(s => s.TransitionTo(SubscriptionStatus.BillingDue, occurredAtUtc), occurredAtUtc);

    /// <summary>Marks subscription as overdue.</summary>
    public void MarkSubscriptionOverdue(DateTimeOffset occurredAtUtc = default) =>
        MutateSubscription(s => s.TransitionTo(SubscriptionStatus.Overdue, occurredAtUtc), occurredAtUtc);

    /// <summary>Cancels a subscription.</summary>
    public void CancelSubscription(DateTimeOffset occurredAtUtc = default) =>
        MutateSubscription(s => s.TransitionTo(SubscriptionStatus.Cancelled, occurredAtUtc), occurredAtUtc);

    /// <summary>Pays subscription period with ledger links.</summary>
    public void PaySubscription(
        DateOnly paidOn,
        Guid journalEntryId,
        Guid ledgerTransactionId,
        DateTimeOffset occurredAtUtc = default) =>
        MutateSubscription(
            s => s.RecordPayment(paidOn, journalEntryId, ledgerTransactionId, occurredAtUtc),
            occurredAtUtc);

    /// <summary>Marks insurance premium as due.</summary>
    public void MarkInsurancePremiumDue(DateTimeOffset occurredAtUtc = default) =>
        MutateInsurancePolicy(p => p.TransitionTo(InsurancePolicyStatus.PremiumDue, closedOn: null, occurredAtUtc), occurredAtUtc);

    /// <summary>Lapses insurance for unpaid premium.</summary>
    public void LapseInsurancePolicy(DateOnly lapsedOn, DateTimeOffset occurredAtUtc = default) =>
        MutateInsurancePolicy(p => p.TransitionTo(InsurancePolicyStatus.Lapsed, lapsedOn, occurredAtUtc), occurredAtUtc);

    /// <summary>Expires insurance coverage.</summary>
    public void ExpireInsurancePolicy(DateOnly expiredOn, DateTimeOffset occurredAtUtc = default) =>
        MutateInsurancePolicy(p => p.TransitionTo(InsurancePolicyStatus.Expired, expiredOn, occurredAtUtc), occurredAtUtc);

    /// <summary>Cancels insurance policy.</summary>
    public void CancelInsurancePolicy(DateTimeOffset occurredAtUtc = default) =>
        MutateInsurancePolicy(p => p.TransitionTo(InsurancePolicyStatus.Cancelled, closedOn: null, occurredAtUtc), occurredAtUtc);

    /// <summary>Pays insurance premium with ledger links.</summary>
    public void PayInsurancePremium(
        DateOnly paidOn,
        Guid journalEntryId,
        Guid ledgerTransactionId,
        DateTimeOffset occurredAtUtc = default) =>
        MutateInsurancePolicy(
            p => p.RecordPremiumPayment(paidOn, journalEntryId, ledgerTransactionId, occurredAtUtc),
            occurredAtUtc);

    /// <summary>Marks an installment as due.</summary>
    public void MarkInstallmentDue(Guid installmentId, DateTimeOffset occurredAtUtc = default)
    {
        var line = GetInstallment(installmentId);
        line.TransitionTo(InstallmentStatus.Due, occurredAtUtc);
        PropagateInstallmentEvents(line);
        RaiseDomainEvent(new ObligationEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>Marks a due installment as overdue.</summary>
    public void MarkInstallmentOverdue(Guid installmentId, DateTimeOffset occurredAtUtc = default)
    {
        var line = GetInstallment(installmentId);
        line.TransitionTo(InstallmentStatus.Overdue, occurredAtUtc);
        PropagateInstallmentEvents(line);
        RaiseDomainEvent(new ObligationEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>Records payment and links ledger artifacts.</summary>
    public void PayInstallment(
        Guid installmentId,
        DateOnly paidOn,
        Guid journalEntryId,
        Guid ledgerTransactionId,
        DateTimeOffset occurredAtUtc = default)
    {
        var line = GetInstallment(installmentId);
        var at = DomainEventTiming.Resolve(occurredAtUtc);

        if (line.Status == InstallmentStatus.Scheduled && paidOn >= line.DueOn)
            line.TransitionTo(InstallmentStatus.Due, at);

        var terminal = paidOn < line.DueOn ? InstallmentStatus.Prepaid : InstallmentStatus.Paid;
        line.RecordSettlement(terminal, paidOn, journalEntryId, ledgerTransactionId, at);
        PropagateInstallmentEvents(line);
        RaiseDomainEvent(new ObligationEditedEvent(LedgerId, Id, at));
    }

    private ObligationInstallment GetInstallment(Guid installmentId) =>
        _installments.FirstOrDefault(i => i.Id == installmentId)
        ?? throw new InvalidOperationException("Installment not found on this obligation.");

    private void PropagateInstallmentEvents(ObligationInstallment line)
    {
        foreach (var ev in line.CollectAndClearDomainEvents())
            RaiseDomainEvent(ev);
    }

    private static Obligation CreateSpecializedRoot(
        Guid id,
        Guid ledgerId,
        ObligationKind kind,
        ObligationDirection direction,
        string title,
        ulong obligationAccountId,
        string currencyCode,
        string? memo,
        ulong? createdBy,
        DateTimeOffset occurredAtUtc)
    {
        var at = DomainEventTiming.Resolve(occurredAtUtc);
        var obligation = new Obligation(id, createdBy)
            .SetLedgerId(ledgerId)
            .SetKind(kind)
            .SetDirection(direction)
            .SetTitle(title)
            .SetMemo(memo)
            .SetObligationAccountId(obligationAccountId)
            .SetCurrencyCode(currencyCode);

        obligation.RaiseDomainEvent(new ObligationCreatedEvent(ledgerId, obligation.Id, kind, direction, at));
        return obligation;
    }

    /// <summary>Factory for <see cref="Update"/> input on the obligation root.</summary>
    public static Obligation Create(
        Guid id,
        Guid ledgerId,
        ObligationKind kind,
        ObligationDirection direction,
        string title,
        ulong obligationAccountId,
        string currencyCode,
        string? memo = null,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default) =>
        CreateSpecializedRoot(
            id,
            ledgerId,
            kind,
            direction,
            title,
            obligationAccountId,
            currencyCode,
            memo,
            createdBy,
            occurredAtUtc);

    /// <summary>Applies editable root fields from <paramref name="input"/>.</summary>
    public void Update(Obligation input, ulong? modifiedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        if (!HasChanges(input))
            return;

        SetTitle(input.Title);
        SetMemo(input.Memo);

        Touch(modifiedBy);
        RaiseDomainEvent(new ObligationEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>Soft-deletes the obligation and owned child rows.</summary>
    public void Delete(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        var at = DomainEventTiming.Resolve(occurredAtUtc);

        foreach (var installment in _installments)
        {
            installment.Delete(deletedBy, at);
            PropagateInstallmentEvents(installment);
        }

        if (_cheque is not null)
        {
            _cheque.Delete(deletedBy, at);
            PropagateChequeEvents(_cheque);
        }

        if (_promissoryNote is not null)
        {
            _promissoryNote.Delete(deletedBy, at);
            PropagatePromissoryNoteEvents(_promissoryNote);
        }

        if (_bankGuarantee is not null)
        {
            _bankGuarantee.Delete(deletedBy, at);
            PropagateBankGuaranteeEvents(_bankGuarantee);
        }

        if (_utilityBill is not null)
        {
            _utilityBill.Delete(deletedBy, at);
            PropagateUtilityBillEvents(_utilityBill);
        }

        if (_subscription is not null)
        {
            _subscription.Delete(deletedBy, at);
            PropagateSubscriptionEvents(_subscription);
        }

        if (_insurancePolicy is not null)
        {
            _insurancePolicy.Delete(deletedBy, at);
            PropagateInsurancePolicyEvents(_insurancePolicy);
        }

        MarkAsRemoved(deletedBy);
        RaiseDomainEvent(new ObligationDeletedEvent(LedgerId, Id, at));
    }

    internal Obligation SetLedgerId(Guid ledgerId)
    {
        LedgerId = ledgerId;
        return this;
    }

    internal Obligation SetKind(ObligationKind kind)
    {
        Kind = kind;
        return this;
    }

    internal Obligation SetDirection(ObligationDirection direction)
    {
        Direction = direction;
        return this;
    }

    internal Obligation SetTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title is required.", nameof(title));
        Title = title.Trim();
        return this;
    }

    internal Obligation SetMemo(string? memo)
    {
        Memo = string.IsNullOrWhiteSpace(memo) ? null : memo.Trim();
        return this;
    }

    internal Obligation SetObligationAccountId(ulong obligationAccountId)
    {
        ObligationAccountId = obligationAccountId;
        return this;
    }

    internal Obligation SetCurrencyCode(string currencyCode)
    {
        var code = currencyCode.Trim().ToUpperInvariant();
        if (code.Length != 3)
            throw new ArgumentException("Currency code must be ISO 4217.", nameof(currencyCode));
        CurrencyCode = code;
        return this;
    }

    internal bool HasChanges(Obligation input) =>
        Title != input.Title
        || Memo != input.Memo;

    private void AttachCheque(ObligationCheque cheque, DateTimeOffset occurredAtUtc)
    {
        if (_cheque is not null)
            throw new InvalidOperationException("Cheque details already attached.");

        _cheque = cheque;
        PropagateChequeEvents(cheque);
    }

    private void MutateIssuedCheque(Action<ObligationCheque> mutate, DateTimeOffset occurredAtUtc)
    {
        var cheque = RequireIssuedCheque();
        mutate(cheque);
        PropagateChequeEvents(cheque);
        RaiseDomainEvent(new ObligationEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    private void MutateReceivedCheque(Action<ObligationCheque> mutate, DateTimeOffset occurredAtUtc)
    {
        var cheque = RequireReceivedCheque();
        mutate(cheque);
        PropagateChequeEvents(cheque);
        RaiseDomainEvent(new ObligationEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    private ObligationCheque RequireIssuedCheque()
    {
        if (Kind != ObligationKind.IssuedCheque || _cheque is null)
            throw new InvalidOperationException("Obligation is not an issued cheque.");
        return _cheque;
    }

    private ObligationCheque RequireReceivedCheque()
    {
        if (Kind != ObligationKind.ReceivedCheque || _cheque is null)
            throw new InvalidOperationException("Obligation is not a received cheque.");
        return _cheque;
    }

    private void PropagateChequeEvents(ObligationCheque cheque)
    {
        foreach (var ev in cheque.CollectAndClearDomainEvents())
            RaiseDomainEvent(ev);
    }

    private void AttachPromissoryNote(ObligationPromissoryNote note)
    {
        if (_promissoryNote is not null)
            throw new InvalidOperationException("Promissory note details already attached.");

        _promissoryNote = note;
        PropagatePromissoryNoteEvents(note);
    }

    private void AttachBankGuarantee(ObligationBankGuarantee guarantee)
    {
        if (_bankGuarantee is not null)
            throw new InvalidOperationException("Bank guarantee details already attached.");

        _bankGuarantee = guarantee;
        PropagateBankGuaranteeEvents(guarantee);
    }

    private void MutatePayablePromissoryNote(Action<ObligationPromissoryNote> mutate, DateTimeOffset occurredAtUtc)
    {
        var note = RequirePayablePromissoryNote();
        mutate(note);
        PropagatePromissoryNoteEvents(note);
        RaiseDomainEvent(new ObligationEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    private void MutateReceivablePromissoryNote(Action<ObligationPromissoryNote> mutate, DateTimeOffset occurredAtUtc)
    {
        var note = RequireReceivablePromissoryNote();
        mutate(note);
        PropagatePromissoryNoteEvents(note);
        RaiseDomainEvent(new ObligationEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    private void MutateBankGuarantee(Action<ObligationBankGuarantee> mutate, DateTimeOffset occurredAtUtc)
    {
        var guarantee = RequireBankGuarantee();
        mutate(guarantee);
        PropagateBankGuaranteeEvents(guarantee);
        RaiseDomainEvent(new ObligationEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    private ObligationPromissoryNote RequirePayablePromissoryNote()
    {
        if (Kind != ObligationKind.PromissoryNote || Direction != ObligationDirection.Payable || _promissoryNote is null)
            throw new InvalidOperationException("Obligation is not a payable promissory note.");
        return _promissoryNote;
    }

    private ObligationPromissoryNote RequireReceivablePromissoryNote()
    {
        if (Kind != ObligationKind.PromissoryNote || Direction != ObligationDirection.Receivable || _promissoryNote is null)
            throw new InvalidOperationException("Obligation is not a receivable promissory note.");
        return _promissoryNote;
    }

    private ObligationBankGuarantee RequireBankGuarantee()
    {
        if (Kind != ObligationKind.BankGuarantee || _bankGuarantee is null)
            throw new InvalidOperationException("Obligation is not a bank guarantee.");
        return _bankGuarantee;
    }

    private void PropagatePromissoryNoteEvents(ObligationPromissoryNote note)
    {
        foreach (var ev in note.CollectAndClearDomainEvents())
            RaiseDomainEvent(ev);
    }

    private void PropagateBankGuaranteeEvents(ObligationBankGuarantee guarantee)
    {
        foreach (var ev in guarantee.CollectAndClearDomainEvents())
            RaiseDomainEvent(ev);
    }

    private void AttachUtilityBill(ObligationUtilityBill bill)
    {
        if (_utilityBill is not null)
            throw new InvalidOperationException("Utility bill details already attached.");

        _utilityBill = bill;
        PropagateUtilityBillEvents(bill);
    }

    private void AttachSubscription(ObligationSubscription subscription)
    {
        if (_subscription is not null)
            throw new InvalidOperationException("Subscription details already attached.");

        _subscription = subscription;
        PropagateSubscriptionEvents(subscription);
    }

    private void AttachInsurancePolicy(ObligationInsurancePolicy policy)
    {
        if (_insurancePolicy is not null)
            throw new InvalidOperationException("Insurance policy details already attached.");

        _insurancePolicy = policy;
        PropagateInsurancePolicyEvents(policy);
    }

    private void MutateUtilityBill(Action<ObligationUtilityBill> mutate, DateTimeOffset occurredAtUtc)
    {
        var bill = RequireUtilityBill();
        mutate(bill);
        PropagateUtilityBillEvents(bill);
        RaiseDomainEvent(new ObligationEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    private void MutateSubscription(Action<ObligationSubscription> mutate, DateTimeOffset occurredAtUtc)
    {
        var subscription = RequireSubscription();
        mutate(subscription);
        PropagateSubscriptionEvents(subscription);
        RaiseDomainEvent(new ObligationEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    private void MutateInsurancePolicy(Action<ObligationInsurancePolicy> mutate, DateTimeOffset occurredAtUtc)
    {
        var policy = RequireInsurancePolicy();
        mutate(policy);
        PropagateInsurancePolicyEvents(policy);
        RaiseDomainEvent(new ObligationEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    private ObligationUtilityBill RequireUtilityBill()
    {
        if (Kind != ObligationKind.UtilityBill || _utilityBill is null)
            throw new InvalidOperationException("Obligation is not a utility bill.");
        return _utilityBill;
    }

    private ObligationSubscription RequireSubscription()
    {
        if (Kind != ObligationKind.Subscription || _subscription is null)
            throw new InvalidOperationException("Obligation is not a subscription.");
        return _subscription;
    }

    private ObligationInsurancePolicy RequireInsurancePolicy()
    {
        if (Kind != ObligationKind.InsurancePolicy || _insurancePolicy is null)
            throw new InvalidOperationException("Obligation is not an insurance policy.");
        return _insurancePolicy;
    }

    private void PropagateUtilityBillEvents(ObligationUtilityBill bill)
    {
        foreach (var ev in bill.CollectAndClearDomainEvents())
            RaiseDomainEvent(ev);
    }

    private void PropagateSubscriptionEvents(ObligationSubscription subscription)
    {
        foreach (var ev in subscription.CollectAndClearDomainEvents())
            RaiseDomainEvent(ev);
    }

    private void PropagateInsurancePolicyEvents(ObligationInsurancePolicy policy)
    {
        foreach (var ev in policy.CollectAndClearDomainEvents())
            RaiseDomainEvent(ev);
    }

    private Obligation(Guid id, ulong? createdBy) : base(id, createdBy)
    {
        _installments = new DomainCollection<ObligationInstallment>();
        Title = null!;
        CurrencyCode = null!;
    }
}