using Common.Application.Cqrs.Abstractions.Queries;

namespace Janus.Application.Contracts.Budgeting.ListEnvelopes;

public sealed record ListBudgetEnvelopesQuery(Guid LedgerId) : IQuery<IReadOnlyList<BudgetEnvelopeDto>>;