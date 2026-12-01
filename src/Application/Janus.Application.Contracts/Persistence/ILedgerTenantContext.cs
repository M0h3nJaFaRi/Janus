namespace Janus.Application.Contracts.Persistence;

/// <summary>
/// Current ledger scope for EF global query filters (tenant stub until full auth).
/// </summary>
public interface ILedgerTenantContext
{
    /// <summary>
    /// Active ledger id for the request; null disables tenant filtering (e.g. platform bootstrap).
    /// </summary>
    Guid? LedgerId { get; }
}