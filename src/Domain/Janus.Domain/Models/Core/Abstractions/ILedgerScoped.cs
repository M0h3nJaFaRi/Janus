namespace Janus.Domain.Models.Core.Abstractions;

/// <summary>
/// Business rows scoped to a single ledger (tenant isolation).
/// </summary>
public interface ILedgerScoped
{
    Guid LedgerId { get; }
}