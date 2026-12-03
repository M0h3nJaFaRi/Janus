namespace Janus.Application.Reporting.Ports;

/// <summary>Lists ledger ids for scheduler backup scope.</summary>
public interface ILedgerIdEnumerator
{
    Task<IReadOnlyList<Guid>> ListLedgerIdsAsync(CancellationToken cancellationToken);
}