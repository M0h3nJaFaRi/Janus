using Common.Application.Cqrs.Abstractions.Queries;
using Janus.Application.Contracts.Ledgers;

namespace Janus.Application.Contracts.Ledgers.ListLedgers;

public sealed record ListLedgersQuery : IQuery<IReadOnlyList<LedgerDto>>;