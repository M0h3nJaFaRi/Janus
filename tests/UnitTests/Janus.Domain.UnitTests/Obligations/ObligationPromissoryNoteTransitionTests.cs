using Janus.Domain.Models.Core.Aggregate.Obligations;
using Janus.Domain.Models.Core.Aggregate.Obligations.Enums;

namespace Janus.Domain.UnitTests.Obligations;

public sealed class ObligationPromissoryNoteTransitionTests
{
    private static Obligation CreatePayable() =>
        Obligation.CreatePayablePromissoryNote(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Vendor note",
            obligationAccountId: 10,
            currencyCode: "IRR",
            dueOn: new DateOnly(2026, 10, 1),
            amount: 2_000_000m,
            counterpartyName: "Vendor");

    private static Obligation CreateReceivable() =>
        Obligation.CreateReceivablePromissoryNote(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Customer note",
            obligationAccountId: 20,
            currencyCode: "IRR",
            dueOn: new DateOnly(2026, 11, 1),
            amount: 1_500_000m,
            counterpartyName: "Customer");

    [Fact]
    public void Payable_happy_path_to_settled()
    {
        var note = CreatePayable();
        note.IssuePayablePromissoryNote();
        note.MarkPayablePromissoryNoteDue();
        note.SettlePayablePromissoryNote(new DateOnly(2026, 10, 1), Guid.NewGuid(), Guid.NewGuid());
        Assert.Equal(PayablePromissoryNoteStatus.Settled, note.PromissoryNote!.PayableStatus);
    }

    [Fact]
    public void Payable_mark_due_without_issue_forbidden()
    {
        var note = CreatePayable();
        Assert.Throws<InvalidOperationException>(() => note.MarkPayablePromissoryNoteDue());
    }

    [Fact]
    public void Receivable_collect_from_due()
    {
        var note = CreateReceivable();
        note.MarkReceivablePromissoryNoteDue();
        note.CollectReceivablePromissoryNote(new DateOnly(2026, 11, 5), Guid.NewGuid(), Guid.NewGuid());
        Assert.Equal(ReceivablePromissoryNoteStatus.Collected, note.PromissoryNote!.ReceivableStatus);
    }

    [Fact]
    public void Receivable_collect_without_due_forbidden()
    {
        var note = CreateReceivable();
        Assert.Throws<InvalidOperationException>(() =>
            note.CollectReceivablePromissoryNote(new DateOnly(2026, 11, 5), Guid.NewGuid(), Guid.NewGuid()));
    }
}