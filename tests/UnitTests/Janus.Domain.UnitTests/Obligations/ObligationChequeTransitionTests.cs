using Janus.Domain.Models.Core.Aggregate.Obligations;
using Janus.Domain.Models.Core.Aggregate.Obligations.Enums;

namespace Janus.Domain.UnitTests.Obligations;

public sealed class ObligationChequeTransitionTests
{
    private static Obligation CreateIssued() =>
        Obligation.CreateIssuedCheque(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Pay supplier",
            obligationAccountId: 10,
            currencyCode: "IRR",
            dueOn: new DateOnly(2026, 8, 1),
            amount: 5_000_000m);

    private static Obligation CreateReceived() =>
        Obligation.CreateReceivedCheque(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Customer cheque",
            obligationAccountId: 20,
            currencyCode: "IRR",
            dueOn: new DateOnly(2026, 9, 1),
            amount: 3_000_000m);

    [Fact]
    public void Issued_happy_path_to_cleared()
    {
        var cheque = CreateIssued();
        cheque.IssueCheque();
        cheque.PresentIssuedCheque();
        cheque.ClearIssuedCheque(new DateOnly(2026, 8, 1), Guid.NewGuid(), Guid.NewGuid());
        Assert.Equal(IssuedChequeStatus.Cleared, cheque.Cheque!.IssuedStatus);
    }

    [Fact]
    public void Issued_present_without_issue_forbidden()
    {
        var cheque = CreateIssued();
        Assert.Throws<InvalidOperationException>(() => cheque.PresentIssuedCheque());
    }

    [Fact]
    public void Issued_cancel_from_draft()
    {
        var cheque = CreateIssued();
        cheque.CancelIssuedCheque();
        Assert.Equal(IssuedChequeStatus.Cancelled, cheque.Cheque!.IssuedStatus);
    }

    [Fact]
    public void Received_deposit_then_clear()
    {
        var cheque = CreateReceived();
        cheque.DepositReceivedCheque();
        cheque.ClearReceivedCheque(new DateOnly(2026, 9, 5), Guid.NewGuid(), Guid.NewGuid());
        Assert.Equal(ReceivedChequeStatus.Cleared, cheque.Cheque!.ReceivedStatus);
    }

    [Fact]
    public void Received_clear_without_deposit_forbidden()
    {
        var cheque = CreateReceived();
        Assert.Throws<InvalidOperationException>(() =>
            cheque.ClearReceivedCheque(new DateOnly(2026, 9, 5), Guid.NewGuid(), Guid.NewGuid()));
    }

    [Fact]
    public void Received_endorse_from_received()
    {
        var cheque = CreateReceived();
        cheque.EndorseReceivedCheque();
        Assert.Equal(ReceivedChequeStatus.Endorsed, cheque.Cheque!.ReceivedStatus);
    }
}