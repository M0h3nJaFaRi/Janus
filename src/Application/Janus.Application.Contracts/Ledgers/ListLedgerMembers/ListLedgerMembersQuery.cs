using Common.Application.Cqrs.Abstractions.Queries;
using Janus.Application.Contracts.Ledgers;

namespace Janus.Application.Contracts.Ledgers.ListLedgerMembers;

public sealed record ListLedgerMembersQuery(Guid LedgerId) : IQuery<IReadOnlyList<LedgerMemberDto>>;