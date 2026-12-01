namespace Janus.Domain.Models.Core.Abstractions;

/// <summary>
/// Marks a type as belonging to a single ledger workspace for tenant isolation.
/// </summary>
public interface ILedgerScoped
{
    /// <summary>
    /// Identifier of the ledger that owns this row.
    /// </summary>
    Guid LedgerId { get; }
}