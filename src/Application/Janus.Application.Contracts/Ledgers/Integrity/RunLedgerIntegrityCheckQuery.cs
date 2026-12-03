using Common.Application.Authorization.Abstraction;
using Common.Application.Cqrs.Abstractions.Queries;

namespace Janus.Application.Contracts.Ledgers.Integrity;

/// <summary>
/// Scans all posted journal entries and reports balance violations (M0-T7).
/// </summary>
public sealed record RunLedgerIntegrityCheckQuery : IQuery<LedgerIntegrityCheckResult>, IAllowAnonymous;