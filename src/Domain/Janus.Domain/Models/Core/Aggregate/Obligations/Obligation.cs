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

    private Obligation()
    {
        _installments = new DomainCollection<ObligationInstallment>();
    }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>Specialization discriminator.</summary>
    public ObligationKind Kind { get; private set; }

    /// <summary>Payable vs receivable cash direction.</summary>
    public ObligationDirection Direction { get; private set; }

    /// <summary>User-visible title.</summary>
    public string Title { get; private set; } = null!;

    /// <summary>Optional notes.</summary>
    public string? Memo { get; private set; }

    /// <summary>Chart account tracking open obligation balance.</summary>
    public ulong ObligationAccountId { get; private set; }

    /// <summary>ISO 4217 currency for installment amounts.</summary>
    public string CurrencyCode { get; private set; } = null!;

    /// <summary>Installment lines ordered by sequence.</summary>
    public IReadOnlyList<ObligationInstallment> Installments => _installments;

    /// <summary>Cheque details when kind is issued or received cheque.</summary>
    public ObligationCheque? Cheque => _cheque;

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
        {
            LedgerId = ledgerId,
            Kind = ObligationKind.InstallmentPlan,
            Direction = direction,
            Title = title.Trim(),
            Memo = string.IsNullOrWhiteSpace(memo) ? null : memo.Trim(),
            ObligationAccountId = obligationAccountId,
            CurrencyCode = code,
        };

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
        string? memo = null,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        var obligation = CreateChequeRoot(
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
        var obligation = CreateChequeRoot(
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

    private static Obligation CreateChequeRoot(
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
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title is required.", nameof(title));

        var code = currencyCode.Trim().ToUpperInvariant();
        if (code.Length != 3)
            throw new ArgumentException("Currency code must be ISO 4217.", nameof(currencyCode));

        var at = DomainEventTiming.Resolve(occurredAtUtc);
        var obligation = new Obligation(id, createdBy)
        {
            LedgerId = ledgerId,
            Kind = kind,
            Direction = direction,
            Title = title.Trim(),
            Memo = string.IsNullOrWhiteSpace(memo) ? null : memo.Trim(),
            ObligationAccountId = obligationAccountId,
            CurrencyCode = code,
        };

        obligation.RaiseDomainEvent(new ObligationCreatedEvent(ledgerId, obligation.Id, kind, direction, at));
        return obligation;
    }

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

    private Obligation(Guid id, ulong? createdBy) : base(id, createdBy)
    {
        _installments = new DomainCollection<ObligationInstallment>();
    }
}