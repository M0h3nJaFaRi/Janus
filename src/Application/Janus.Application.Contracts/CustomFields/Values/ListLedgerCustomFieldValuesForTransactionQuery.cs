using Common.Application.Cqrs.Abstractions.Queries;

namespace Janus.Application.Contracts.CustomFields.Values;

public sealed record ListLedgerCustomFieldValuesForTransactionQuery(
    Guid LedgerId,
    Guid LedgerTransactionId) : IQuery<IReadOnlyList<LedgerCustomFieldValueDto>>;