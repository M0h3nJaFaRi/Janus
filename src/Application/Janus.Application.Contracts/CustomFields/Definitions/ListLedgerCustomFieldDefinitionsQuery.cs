using Common.Application.Cqrs.Abstractions.Queries;
using Janus.Application.Contracts.CustomFields.Enums;

namespace Janus.Application.Contracts.CustomFields.Definitions;

public sealed record ListLedgerCustomFieldDefinitionsQuery(
    Guid LedgerId,
    CustomFieldAppliesToApi? AppliesTo) : IQuery<IReadOnlyList<LedgerCustomFieldDefinitionDto>>;