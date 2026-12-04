namespace Janus.Domain.Models.Core.Aggregate.ChequeBooks.Repository;

/// <summary>Persistence port for cheque books (OBL-06).</summary>
public interface IChequeBookRepository
{
    Task<ChequeBook?> GetByIdAsync(Guid ledgerId, Guid chequeBookId, CancellationToken cancellationToken = default);

    Task<ChequeBook?> GetByIdForUpdateAsync(Guid ledgerId, Guid chequeBookId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ChequeBook>> ListAsync(Guid ledgerId, CancellationToken cancellationToken = default);

    Task AddAsync(ChequeBook chequeBook, CancellationToken cancellationToken = default);
}