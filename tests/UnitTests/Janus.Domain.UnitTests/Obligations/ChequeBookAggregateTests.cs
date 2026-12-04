using Janus.Domain.Models.Core.Aggregate.ChequeBooks;
using Janus.Domain.Models.Core.Aggregate.ChequeBooks.Enums;
using Janus.Domain.Models.Core.Aggregate.Obligations;

namespace Janus.Domain.UnitTests.Obligations;

public sealed class ChequeBookAggregateTests
{
    [Fact]
    public void Create_materializes_available_leaves()
    {
        var book = ChequeBook.Create(Guid.NewGuid(), Guid.NewGuid(), "Main book", "100", 2, "Bank Melli");
        Assert.Equal(2, book.Leaves.Count);
        Assert.All(book.Leaves, l => Assert.Equal(ChequeLeafStatus.Available, l.Status));
    }

    [Fact]
    public void Link_leaf_updates_status_and_cheque_obligation()
    {
        var ledgerId = Guid.NewGuid();
        var book = ChequeBook.Create(Guid.NewGuid(), ledgerId, "Book", "500", 1);
        var obligationId = Guid.NewGuid();
        var leaf = book.ReserveLeafForIssuance();
        book.LinkLeafToIssuedCheque(leaf.Id, obligationId);

        Assert.Equal(ChequeLeafStatus.Used, leaf.Status);
        Assert.Equal(obligationId, leaf.IssuedChequeObligationId);

        var cheque = Obligation.CreateIssuedCheque(
            obligationId,
            ledgerId,
            "Pay",
            10,
            "IRR",
            new DateOnly(2026, 12, 1),
            1_000m,
            chequeNumber: leaf.SerialNumber,
            chequeBookId: book.Id,
            chequeLeafId: leaf.Id);
        Assert.Equal(book.Id, cheque.Cheque!.ChequeBookId);
    }

    [Fact]
    public void Spoil_available_leaf_succeeds()
    {
        var book = ChequeBook.Create(Guid.NewGuid(), Guid.NewGuid(), "Book", "1", 1);
        var leafId = book.Leaves[0].Id;
        book.SpoilLeaf(leafId);
        Assert.Equal(ChequeLeafStatus.Spoiled, book.Leaves[0].Status);
    }
}