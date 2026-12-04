using Janus.Application.Contracts.Obligations;
using Janus.Domain.Models.Core.Aggregate.ChequeBooks;
using Janus.Domain.Models.Core.Aggregate.ChequeBooks.Entities;

namespace Janus.Application.Obligations;

internal static class ChequeBookMapping
{
    public static ChequeBookDto ToDto(this ChequeBook book) =>
        new(
            book.Id,
            book.LedgerId,
            book.Title,
            book.BankName,
            book.SerialStart,
            book.LeafCount,
            book.Leaves.OrderBy(l => l.SequenceNumber).Select(l => l.ToDto()).ToArray());

    private static ChequeLeafDto ToDto(this ChequeLeaf leaf) =>
        new(leaf.Id, leaf.SequenceNumber, leaf.SerialNumber, leaf.Status.ToApi(), leaf.IssuedChequeObligationId);
}