using Common.Application.Cqrs.Abstractions.Commands;
using Janus.Application.Contracts.CustomFields.Enums;

namespace Janus.Application.Contracts.CustomFields.Definitions;

public sealed record CreateLedgerCustomFieldDefinitionCommand(
    Guid LedgerId,
    string Name,
    CustomFieldValueTypeApi ValueType,
    CustomFieldAppliesToApi AppliesTo,
    IReadOnlyList<string> SelectOptions,
    Guid IdempotencyId) : IIdempotentCommand<LedgerCustomFieldDefinitionDto>;