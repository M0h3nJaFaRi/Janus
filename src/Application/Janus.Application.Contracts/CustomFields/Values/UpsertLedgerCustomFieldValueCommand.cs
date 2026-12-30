using Common.Application.Cqrs.Abstractions.Commands;

namespace Janus.Application.Contracts.CustomFields.Values;

public sealed record UpsertLedgerCustomFieldValueCommand(
    Guid LedgerId,
    Guid DefinitionId,
    Guid LedgerTransactionId,
    CustomFieldValuePayloadDto Value,
    Guid IdempotencyId) : IIdempotentCommand<LedgerCustomFieldValueDto>;