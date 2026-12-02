using Common.Application.Cqrs.Abstractions.Queries;

namespace Janus.Application.Contracts.Ledgers.Queries;

public sealed record ListLedgersQuery : IQuery<IReadOnlyList<LedgerDto>>;

public sealed record GetLedgerQuery(Guid LedgerId) : IQuery<LedgerDto>;

public sealed record ListLedgerMembersQuery(Guid LedgerId) : IQuery<IReadOnlyList<LedgerMemberDto>>;