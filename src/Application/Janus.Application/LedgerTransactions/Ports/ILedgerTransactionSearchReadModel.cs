using Janus.Application.Contracts.LedgerTransactions;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.ValueObjects;

namespace Janus.Application.LedgerTransactions.Ports;

public interface ILedgerTransactionSearchReadModel
{
    Task<IReadOnlyList<LedgerTransactionDto>> SearchAsync(
        Guid ledgerId,
        LedgerTransactionSearchSpec spec,
        int skip,
        int take,
        CancellationToken cancellationToken = default);
}