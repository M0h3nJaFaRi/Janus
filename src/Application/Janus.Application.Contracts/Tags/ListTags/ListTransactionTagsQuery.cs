using Common.Application.Cqrs.Abstractions.Queries;
using Janus.Application.Contracts.Tags;

namespace Janus.Application.Contracts.Tags.ListTags;

public sealed record ListTransactionTagsQuery(Guid LedgerId) : IQuery<IReadOnlyList<TransactionTagDto>>;