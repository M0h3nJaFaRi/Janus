using Common.Application.Cqrs.Abstractions.Queries;
using Janus.Application.Contracts.Ledgers;

namespace Janus.Application.Contracts.Ledgers.GetLedger;

public sealed record GetLedgerQuery(Guid LedgerId) : IQuery<LedgerDto>;