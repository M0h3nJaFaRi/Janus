using Common.Application.Cqrs.Abstractions.Commands;

namespace Janus.Application.Contracts.CustomFields.Definitions;

public sealed record UpdateLedgerCustomFieldDefinitionCommand(
    Guid LedgerId,
    Guid DefinitionId,
    string Name,
    IReadOnlyList<string> SelectOptions,
    Guid IdempotencyId) : IIdempotentCommand<LedgerCustomFieldDefinitionDto>;