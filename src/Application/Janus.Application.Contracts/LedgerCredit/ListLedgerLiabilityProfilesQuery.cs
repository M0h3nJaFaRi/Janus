using Common.Application.Cqrs.Abstractions.Queries;

namespace Janus.Application.Contracts.LedgerCredit;

public sealed record ListLedgerLiabilityProfilesQuery(Guid LedgerId) : IQuery<IReadOnlyList<LedgerLiabilityProfileDto>>;